using System;
using System.Text;

namespace KevChess.Core
{
    /// <summary>Stockage clé/valeur minimal (PlayerPrefs dans le jeu, dictionnaire dans les tests).</summary>
    public interface IKeyValueStore
    {
        bool Has(string key);
        string Get(string key);
        void Set(string key, string value);
        void Delete(string key);
        void Flush();
    }

    /// <summary>
    /// Emplacement de sauvegarde robuste : enveloppe versionnée « KC2|somme|charge », somme FNV-1a contre la
    /// corruption, copie de secours de l'écriture précédente, relecture de l'ancien format brut (v1).
    /// Logique pure : testable sans Unity.
    /// </summary>
    public sealed class SaveSlot
    {
        public const string Magic = "KC2";
        readonly IKeyValueStore store;
        readonly string legacyKey, primaryKey, backupKey;

        public SaveSlot(IKeyValueStore store, string baseKey)
        {
            this.store = store;
            legacyKey = baseKey + ".v1";
            primaryKey = baseKey + ".v2";
            backupKey = baseKey + ".v2.bak";
        }

        public static uint Fnv1a(string text)
        {
            uint h = 2166136261;
            foreach (byte b in Encoding.UTF8.GetBytes(text)) { h ^= b; h *= 16777619; }
            return h;
        }

        public static string Wrap(string payload) => Magic + "|" + Fnv1a(payload).ToString("x8") + "|" + payload;

        public static bool TryUnwrap(string raw, out string payload)
        {
            payload = null;
            if (string.IsNullOrEmpty(raw) || !raw.StartsWith(Magic + "|", StringComparison.Ordinal)) return false;
            int second = raw.IndexOf('|', Magic.Length + 1);
            if (second < 0) return false;
            string sum = raw.Substring(Magic.Length + 1, second - Magic.Length - 1);
            string body = raw.Substring(second + 1);
            if (!string.Equals(sum, Fnv1a(body).ToString("x8"), StringComparison.Ordinal)) return false;
            payload = body;
            return true;
        }

        /// <summary>Écrit la charge ; l'écriture valide précédente devient la copie de secours.</summary>
        public void Write(string payload)
        {
            if (store.Has(primaryKey))
            {
                string old = store.Get(primaryKey);
                if (TryUnwrap(old, out _)) store.Set(backupKey, old);
            }
            store.Set(primaryKey, Wrap(payload));
            store.Delete(legacyKey);
            store.Flush();
        }

        /// <summary>Charge valide la plus récente : principale, sinon secours, sinon ancien format ; null si rien.</summary>
        public string Read(Func<string, bool> accepts = null)
        {
            foreach (var key in new[] { primaryKey, backupKey })
            {
                if (store.Has(key) && TryUnwrap(store.Get(key), out var p) && (accepts == null || accepts(p))) return p;
            }
            if (store.Has(legacyKey))
            {
                string legacy = store.Get(legacyKey);
                if (!string.IsNullOrEmpty(legacy) && (accepts == null || accepts(legacy))) return legacy;
            }
            return null;
        }

        public bool Exists => Read() != null;

        public void Clear()
        {
            store.Delete(primaryKey); store.Delete(backupKey); store.Delete(legacyKey);
            store.Flush();
        }
    }
}
