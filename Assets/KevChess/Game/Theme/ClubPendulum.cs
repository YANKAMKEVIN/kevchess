using UnityEngine;
using UnityEngine.UI;

namespace KevChess.Game.Theme
{
    /// <summary>
    /// Pendule d'échecs mécanique dessinée dans l'interface : boîtier de bois, deux cadrans de papier (aiguille des minutes,
    /// trotteuse brique, drapeau), un poussoir par camp (levé du côté dont la pendule tourne), nom et temps de chaque joueur.
    /// La trotteuse avance d'un cran par seconde avec un petit rebond (<see cref="ClockDial.Rebound"/>) : c'est le mouvement
    /// signature au repos. Coût : les aiguilles ne bougent qu'au changement de seconde, plus 0,16 s de rebond.
    /// </summary>
    public sealed class ClubPendulum : MonoBehaviour
    {
        /// <summary>Un côté de la pendule (0 = Blancs à gauche, 1 = Noirs à droite).</summary>
        public sealed class Face
        {
            public RectTransform Root, Dial, Minute, Second, Flag, Nub;
            public Text Name, Score, Clock;
            public Image Turn;
            internal long Tick = -1;
            internal float TickedAt = -10f;
            internal double SecondBase;
            internal bool Running;
        }

        const float DialSize = 128f, Inset = 22f;

        public Face White { get; private set; }
        public Face Black { get; private set; }

        /// <summary>Horloge libre : les trotteuses avancent avec le temps réel (écran titre, emblème du club).</summary>
        public bool FreeRun { get; set; }

        float freeStart;

        public Face this[int side] => side == 0 ? White : Black;

        /// <summary>Construit la pendule dans <paramref name="parent"/> (qui en fixe la taille).</summary>
        public static ClubPendulum Build(RectTransform parent, string whiteName, string blackName, int nameSize = 38, int clockSize = 58)
        {
            var root = NewRect("Pendulum", parent);
            Stretch(root);
            var p = root.gameObject.AddComponent<ClubPendulum>();
            // Poussoirs d'abord : ils dépassent du haut du boîtier, dessinés derrière lui.
            var nubs = new RectTransform[2];
            for (int i = 0; i < 2; i++)
            {
                // Poussoir : petit bouton d'encre à chapeau de laiton figuré par un filet crème.
                var nub = NewImage(i == 0 ? "NubWhite" : "NubBlack", root, ClubTheme.Get(ClubShape.Felt), ClubTheme.ToColor(ClubPalette.WoodGrain));
                nub.type = Image.Type.Sliced;
                nubs[i] = nub.rectTransform;
                nubs[i].anchorMin = nubs[i].anchorMax = new Vector2(i == 0 ? 0.25f : 0.75f, 1f);
                nubs[i].pivot = new Vector2(0.5f, 1f);
                nubs[i].sizeDelta = new Vector2(64, 40);
                var cap = NewImage("Cap", nubs[i], ClubTheme.White, ClubTheme.ToColor(ClubPalette.PaperShade));
                cap.rectTransform.anchorMin = new Vector2(0.12f, 1f);
                cap.rectTransform.anchorMax = new Vector2(0.88f, 1f);
                cap.rectTransform.pivot = new Vector2(0.5f, 1f);
                cap.rectTransform.offsetMin = new Vector2(0, -6);
                cap.rectTransform.offsetMax = new Vector2(0, -2);
            }
            var caseImg = NewImage("Case", root, ClubTheme.Get(ClubShape.Wood), Color.white);
            caseImg.type = Image.Type.Sliced;
            Stretch(caseImg.rectTransform);
            ClubSurface.Mark(caseImg.gameObject, ClubSurfaceKind.Wood);
            // Filet crème entre les deux cadrans (la vitre du milieu d'une vraie pendule).
            var mid = NewImage("Divider", caseImg.rectTransform, ClubTheme.White, ClubTheme.ToColor(ClubPalette.WoodGrain));
            mid.rectTransform.anchorMin = new Vector2(0.5f, 0.12f);
            mid.rectTransform.anchorMax = new Vector2(0.5f, 0.88f);
            mid.rectTransform.sizeDelta = new Vector2(4, 0);

            p.White = BuildFace(caseImg.rectTransform, 0, whiteName, nameSize, clockSize);
            p.Black = BuildFace(caseImg.rectTransform, 1, blackName, nameSize, clockSize);
            p.White.Nub = nubs[0];
            p.Black.Nub = nubs[1];
            p.SetRunning(-1);
            p.freeStart = Time.unscaledTime;
            return p;
        }

        static Face BuildFace(RectTransform caseRt, int side, string name, int nameSize, int clockSize)
        {
            bool right = side == 1;
            var f = new Face();
            f.Root = NewRect(right ? "Black" : "White", caseRt);
            f.Root.anchorMin = new Vector2(right ? 0.5f : 0f, 0f);
            f.Root.anchorMax = new Vector2(right ? 1f : 0.5f, 1f);
            f.Root.offsetMin = f.Root.offsetMax = Vector2.zero;

            // Cadran au bord extérieur, comme sur une pendule de club.
            var dial = NewImage("Dial", f.Root, ClubTheme.Get(ClubShape.Dial), Color.white);
            f.Dial = dial.rectTransform;
            f.Dial.anchorMin = f.Dial.anchorMax = new Vector2(right ? 1f : 0f, 0.5f);
            f.Dial.pivot = new Vector2(0.5f, 0.5f);
            f.Dial.anchoredPosition = new Vector2(right ? -(Inset + DialSize / 2) : Inset + DialSize / 2, 0);
            f.Dial.sizeDelta = new Vector2(DialSize, DialSize);
            ClubSurface.Mark(dial.gameObject, ClubSurfaceKind.Paper);

            var flag = NewImage("Flag", f.Dial, ClubTheme.Get(ClubShape.Flag), Color.white);
            f.Flag = flag.rectTransform;
            f.Flag.anchorMin = f.Flag.anchorMax = new Vector2(0.5f, 0.5f);
            f.Flag.pivot = new Vector2(0.05f, 0.4f);
            f.Flag.anchoredPosition = new Vector2(4, 30);
            f.Flag.sizeDelta = new Vector2(30, 30);

            f.Minute = Hand("Minute", f.Dial, 7f, 40f, ClubTheme.Ink, 0f);
            f.Second = Hand("Second", f.Dial, 3f, 52f, ClubTheme.Brick, 0.18f);
            var cap = NewImage("Cap", f.Dial, ClubTheme.White, ClubTheme.Ink);
            cap.rectTransform.sizeDelta = new Vector2(12, 12);
            cap.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);

            f.Turn = NewImage("Turn", f.Root, ClubTheme.White, ClubTheme.Brick);
            var tr = f.Turn.rectTransform;
            tr.anchorMin = new Vector2(0f, 0f);
            tr.anchorMax = new Vector2(1f, 0f);
            tr.pivot = new Vector2(0.5f, 0f);
            tr.offsetMin = new Vector2(Inset, 12);
            tr.offsetMax = new Vector2(-Inset, 20);

            var align = right ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
            f.Name = Label("Name", f.Root, name, nameSize, FontStyle.Bold, align);
            f.Clock = Label("Clock", f.Root, "", clockSize, FontStyle.Bold, right ? TextAnchor.LowerRight : TextAnchor.LowerLeft);
            f.Clock.horizontalOverflow = HorizontalWrapMode.Overflow;
            f.Score = Label("Score", f.Root, "", 30, FontStyle.Italic, right ? TextAnchor.LowerLeft : TextAnchor.LowerRight);
            if (f.Score is ClubText st) st.SetTone(ClubTone.Soft);
            LayoutTexts(f, side, true);
            return f;
        }

        static RectTransform Hand(string name, RectTransform dial, float width, float length, Color color, float tail)
        {
            var img = NewImage(name, dial, ClubTheme.White, color);
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, tail / (1f + tail));
            rt.sizeDelta = new Vector2(width, length * (1f + tail));
            rt.anchoredPosition = Vector2.zero;
            return rt;
        }

        static void LayoutTexts(Face f, int side, bool timed)
        {
            bool right = side == 1;
            float outer = timed ? Inset + DialSize + 18f : Inset + 6f;
            float inner = 18f;
            float left = right ? inner : outer, rightPad = right ? outer : inner;
            Offsets(f.Name.rectTransform, left, timed ? 86 : 28, rightPad, 18);
            f.Name.alignment = timed ? (right ? TextAnchor.UpperRight : TextAnchor.UpperLeft) : (right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft);
            Offsets(f.Clock.rectTransform, left, 22, rightPad, 70);
            Offsets(f.Score.rectTransform, left, 26, rightPad, 96);
            f.Score.alignment = right ? TextAnchor.LowerLeft : TextAnchor.LowerRight;
            if (!timed) f.Score.alignment = right ? TextAnchor.LowerRight : TextAnchor.LowerLeft;
        }

        /// <summary>Pendule réglée (cadrans et temps visibles) ou partie sans limite (noms seuls).</summary>
        public void SetTimed(bool timed)
        {
            for (int side = 0; side < 2; side++)
            {
                var f = this[side];
                f.Dial.gameObject.SetActive(timed);
                f.Clock.gameObject.SetActive(timed);
                LayoutTexts(f, side, timed);
            }
        }

        /// <summary>Camp dont la pendule tourne (-1 : aucun) : son poussoir est levé et son côté souligné de brique.</summary>
        public void SetRunning(int side)
        {
            for (int i = 0; i < 2; i++)
            {
                var f = this[i];
                f.Running = i == side;
                f.Turn.enabled = f.Running;
                f.Nub.anchoredPosition = new Vector2(0, f.Running ? 24f : 10f);
            }
        }

        /// <summary>Met les aiguilles d'un côté à l'heure : seulement quand la seconde affichée change.</summary>
        public void SetTime(int side, double remainingSeconds)
        {
            var f = this[side];
            long tick = ClockDial.Tick(remainingSeconds);
            if (tick == f.Tick) return;
            bool stepped = f.Tick >= 0 && f.Running;
            f.Tick = tick;
            if (stepped) f.TickedAt = Time.unscaledTime;
            f.Minute.localRotation = Clockwise(ClockDial.MinuteAngle(remainingSeconds));
            f.SecondBase = ClockDial.SecondAngle(remainingSeconds);
            f.Second.localRotation = Clockwise(f.SecondBase);
            f.Flag.localRotation = Quaternion.Euler(0, 0, (float)ClockDial.FlagAngle(remainingSeconds));
        }

        void Update()
        {
            if (FreeRun) FreeTick();
            for (int i = 0; i < 2; i++)
            {
                var f = this[i];
                if (f == null) continue;
                float since = Time.unscaledTime - f.TickedAt;
                if (since > (float)ClockDial.ReboundSeconds + 0.05f) continue;
                f.Second.localRotation = Clockwise(f.SecondBase + ClockDial.Rebound(since));
            }
        }

        void FreeTick()
        {
            double elapsed = Time.unscaledTime - freeStart;
            var f = White;
            long tick = (long)elapsed;
            if (tick == f.Tick) return;
            f.Tick = tick;
            f.TickedAt = Time.unscaledTime;
            f.SecondBase = ClockDial.SecondAngleElapsed(elapsed) + 90.0;
            f.Second.localRotation = Clockwise(f.SecondBase);
        }

        /// <summary>Remet l'horloge libre à un instant donné (aiguilles posées, sans rebond).</summary>
        public void SetFace(int side, double minuteAngle, double secondAngle)
        {
            var f = this[side];
            f.Minute.localRotation = Clockwise(minuteAngle);
            f.SecondBase = secondAngle;
            f.Second.localRotation = Clockwise(secondAngle);
            f.Flag.localRotation = Quaternion.Euler(0, 0, (float)ClockDial.FlagRestDegrees);
        }

        static Quaternion Clockwise(double degrees) => Quaternion.Euler(0, 0, -(float)degrees);

        // ------------------------------------------------------------------ outils

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        static Image NewImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var img = NewRect(name, parent).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        static Text Label(string name, Transform parent, string text, int size, FontStyle style, TextAnchor align)
        {
            var t = NewRect(name, parent).gameObject.AddComponent<ClubText>();
            ClubTheme.SetStyle(t, style);
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Max(18, size / 2);
            t.resizeTextMaxSize = size;
            t.color = Color.white;
            return t;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        static void Offsets(RectTransform rt, float left, float bottom, float right, float top)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }
    }
}
