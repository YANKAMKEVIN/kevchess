# Identité visuelle : « feuille de partie de club d'échecs »

Refonte du 7 décembre 2026 (version 0.2.0, branche `claude/identite-*`). L'interface ne ressemble plus à un menu néon
générique : elle se lit comme le matériel d'un club d'échecs. Une feuille de partie où l'on note les coups à la main,
une pendule mécanique pour le temps, un tapis de feutre vert cerclé de bois. Tout le code de l'identité est rassemblé
dans `Assets/KevChess/Game/Theme/` ; `UIKit` (Game/UI) n'en est plus que la façade.

## Les cinq choix

| Choix | Décision | Où |
|---|---|---|
| Matière | Feutre vert (fenêtres, barres du HUD) cerclé de bois de noyer ; papier crème (fiches, feuilles, cadrans) ; encre noire et brique. Aucun verre, aucun liseré néon, aucun dégradé | `ClubPalette`, `ClubShapes` (feutre fibré, bois veiné, feuille, cadran : dessinés une fois en mémoire), `ClubTheme.Get` |
| Lettrage | **Old Standard TT** (SIL OFL 1.1, embarquée avec sa licence dans `Resources/Fonts/`) : romain pour le texte, gras pour titres et fiches, **italique pour l'écriture de la feuille** (notation des coups, modes du sommaire, valeurs des réglages). Accents français vérifiés par code (fontTools) et par test | `ClubTheme.Regular/Bold/Script`, `ClubVocabulary.DisplayGlyphs` |
| Forme des boutons | **Fiche à coin corné** : rectangle de papier à angles droits, coin supérieur droit replié, marge brique verticale à gauche (la règle de la feuille de partie), ombre portée de 3 px. Fiche choisie : encrée (libellé crème). Action principale : brique profonde | `ClubShapes.Fiche`, `UIKit.Button`, `UIKit.Select`, `UIKit.Primary` |
| Vocabulaire | Verbe principal **« Ouvrir »** : « Ouvrir la partie » (jamais « Jouer »). « Revanche », « Pendule arrêtée » (pause), « Salle du club », résultat en notation de tournoi (1 – 0, 0 – 1, ½ – ½), « Signature des joueurs », date du jour sur la feuille | `ClubVocabulary` |
| Mouvement au repos | **Échappement de la pendule** : la trotteuse avance d'un cran par seconde puis rebondit de 2,4° pendant 0,16 s, comme une vraie pendule mécanique. Sur l'écran titre, la pendule du club tourne seule ; en partie, la trotteuse du camp au trait | `ClockDial.Rebound`, `ClubPendulum` |

## Palette

| Rôle | Couleur | Texte posé dessus |
|---|---|---|
| Feutre | `#1E3B2C` | crème (9,9:1) |
| Papier | `#EFE6D2` | encre (15,2:1) |
| Encre | `#111111` | crème |
| Brique | `#B5452C` | aucun : 4,4:1 sur le papier, la brique pure est réservée aux traits (marges, soulignés, drapeau, trotteuse) |

Nuances, toutes des mélanges des quatre couleurs : brique profonde (brique + 20 % d'encre, texte brique et fond de l'action
principale, 5,8:1), brique claire (alerte écrite sur le feutre ou le bois), encre diluée et crème voilée (textes
secondaires), noyer et veine (bois), feutre ombré, papier ombré.

Les écrans d'origine passent encore des couleurs néon (`UIKit.Cyan`, `Magenta`, `TextDim`, `Danger`) : ce ne sont plus que
des **rôles**. `ClubText` et `ClubImage` (sous-classes de `Text` et `Image`) lisent la couleur demandée comme un rôle
(`ClubPalette.ToneOf` : courant, secondaire, mise en avant, alerte) et l'écrivent avec l'encre de la surface qui les porte
(`ClubSurface`, la plus proche au-dessus). Quand une fiche est choisie, `ClubSurface.SetKind` réencre une fois ses
libellés ; rien n'est recalculé à chaque image.

## Écrans refaits

- **Écran titre** (`Hud.Title.cs`) : en-tête de lettre du cercle aligné à gauche (« CERCLE D'ÉCHECS », KevChess, filet
  brique, devise en italique), pendule du club en haut à droite, plateau qui tourne au milieu, feuille de partie en bas
  (légèrement de biais) : action principale en fiche brique, puis les modes écrits à la main dans les colonnes N°, Blancs,
  Noirs. Plus d'affiche centrée.
- **Menus et fenêtres** : contre l'IA, partie à deux, réglages (les lignes de 48 pt défilent), licences, puzzles,
  « Pendule arrêtée » (actions de partie), confirmation, promotion (pièces blanches en crème sur fiche encrée, noires à
  l'encre sur papier), liste des coups (« Feuille de partie »), analyse (courbe tracée à la brique sur papier), feuille de
  résultat (papier, résultat écrit en grand, signature, confettis de papier).
- **HUD de partie** : pendule mécanique en bois (deux cadrans, aiguille des minutes qui monte vers midi, drapeau qui se lève
  sous 10 s, poussoir levé et filet brique du côté qui joue), bande de feuille de partie avec les derniers coups écrits à la
  main (le dernier à l'encre brique), barre d'actions en fiches, conseils sur un carton de feutre (plus de bulle crème),
  barre de revue (← →). Le mode Légendes hérite des mêmes fiches et matières.
- **Plateau 3D** : nouveau thème « Club » (noyer et érable, pièces d'ivoire et d'ébène, reflets brique et crème, salle vert
  feutre sans ciel nébuleuse), thème par défaut d'un nouveau joueur. Les quatre thèmes néon restent au choix dans les
  Réglages ; un joueur qui avait déjà choisi un thème le garde.

## Accessibilité et performance

- Contraste : chaque rôle de texte atteint 4,5:1 sur chaque surface (test `Every_text_role_reaches_body_contrast_on_every_surface`).
- Cibles tactiles : 132 px de référence au minimum (48 pt sur un téléphone de 393 pt de large, `ClubMetrics`) pour les
  fiches, lignes, boutons de revue et barre d'actions du mode classique.
- Zones sûres : le HUD reste dans `SafeArea` ; les fenêtres sont centrées.
- Coût : sprites dessinés une fois ; aucune animation d'interface par image hors la pendule (aiguilles mises à jour au
  changement de seconde, 0,16 s de rebond par seconde), la respiration du cadran de l'IA pendant sa réflexion et les
  confettis de victoire.

## Tests

`tests/KevChess.Tests/Theme/ClubThemeTests.cs` (hors moteur, dans la CI) : palette exacte, nuances issues de la palette,
contrastes WCAG de chaque rôle sur chaque surface, brique pure jamais utilisée pour du texte, contraste des traits (3:1),
correspondance des couleurs héritées, verbe « Ouvrir » et absence de « jouer », longueur des libellés, glyphes déclarés
réellement présents dans les trois graisses embarquées (lecture de la table `cmap`), licence OFL, accents, date française,
notation des résultats, cibles tactiles, formes (coin corné, marge brique, cadran, feutre sans bleu néon, bords 9-slice),
mécanique de la pendule (minutes, crans entiers, rebond bref, drapeau).

## Captures

`~/dev/_identites/kevchess-avant-apres.png` (avant en haut, après en bas). Recette avec captures :
`KevChess.app/Contents/MacOS/KevChess -screen-fullscreen 0 -screen-width 720 -screen-height 1280 -kevchess-autotest <dossier>`.

## Reste à faire

- Mode Légendes : son écran de préparation, très dense, garde des boutons de 88 à 110 px de référence (sous les 48 pt).
- Revoir sur téléphone (A17) : lisibilité d'Old Standard aux petites tailles, rendu du thème Club en Android.
