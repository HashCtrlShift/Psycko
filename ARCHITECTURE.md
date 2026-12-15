# Psycko — architecture

Document de structure dérivé de la page Notion « Arborescence du code » et complété par la Configuration technique. Les règles métier et de travail sont dans `CLAUDE.md`. Les chemins et noms décrivent la structure cible validée ; ne pas créer les dossiers réseau/serveur avant le Palier 5.

## 1. Assemblies, couches et dépendances

| Assembly/couche | Langage / rôle | Dépendances |
| --- | --- | --- |
| `Psycko.Core` | C# pur : `Domain`, `Rules`, `Interfaces`, événements, journaux et services métier | Domain indépendant ; Rules s’appuie sur Domain ; Core sans Unity ni Photon |
| `Psycko.Bots` | C# pur, agents automatisés | Core |
| `Psycko.Presentation` | Unity 2D : vues, contrôleurs, animations et localisation | Core et Bots, via les Interfaces |
| `Psycko.Progression` | C# pur : ELO, Ligues, Succès, déblocages et tchat | Core, sans Unity |
| `Psycko.Core.Tests` | Tests NUnit EditMode du Core | Core ; actifs au Palier 3 |
| `Psycko.Bots.Tests` | Tests NUnit EditMode des bots | Bots et Core ; actifs au Palier 3 |

Sens général : Présentation → Bots → Core. Le Core n’a aucune dépendance à `UnityEngine`, Photon, PlayFab, aux vues ou aux chaînes affichées. Une Assembly Definition par couche ; les dépendances inverses doivent être interdites par la configuration Unity. `Progression/` est créé vide au Palier 0. Dossiers et assemblies Réseau et Serveur dédié : créés seulement au Palier 5.

Le Core partagé s’exécute : localement sur l’appareil pour l’entraînement sans réseau ; sur l’appareil du créateur (mode Hôte Photon) pour une partie personnalisée ; sur un serveur dédié autoritaire en partie classée. La Présentation utilise les mêmes Interfaces dans les trois cas.

## 2. Ordre de création des dossiers

1. **Palier 0** — créer `Core/`, `Bots/`, `Presentation/`, `Progression/` (vide), `Tests/` et `Tools/PsyckoConsole/`. Assemblies principales Core, Bots, Presentation, Progression et assemblies de tests selon tickets.
2. **Palier 1** — écrire le Core en premier, en C# pur. Les fichiers sont partagés avec le projet dotnet de la console ; une compilation Core ne requiert ni Unity ni une scène.
3. **Palier 2** — implémenter RandomBot et la console, puis les simulations.
4. **Palier 3** — activer les tests NUnit EditMode et Unity Code Coverage dans les assemblies de tests, après jeu jouable en console.
5. **Palier 4** — compléter la Présentation locale, pilotée par événements ; ensuite les builds Android et PC (4A puis 4B).
6. **Palier 5** — seulement ici, créer les dossiers/assemblies Réseau et Serveur dédié, puis transport, autorité et intégrations en ligne.

## 3. Arborescence Core et fichiers

```text
Assets/Scripts/Core/                    (C# pur, zéro dépendance Unity)
├── Domain/
│   ├── Cards/                          Card, Rank, Suit, CardKind, JokerType
│   ├── Table/                          Deck, Pile, Play, PileConstraint
│   ├── Players/                        Player, PlayerZones, PlayerStatus
│   ├── Config/                         GameConfig, GameMode, MatchType,
│   │                                   RankedConfigCatalog, RulesVersion
│   ├── PowerCards/                     PowerCard, PowerCardEffect
│   ├── GameState
│   ├── GamePhase
│   └── TurnDirection
├── Rules/
│   ├── Setup/                          DeckBuilder, Dealer, GameConfigValidator,
│   │                                   PreGameSwap, FirstPlayerSelector
│   ├── Comparison/                     HeightComparison
│   ├── Validation/                     ConstraintResolver, CardPlayability,
│   │                                   PlayValidator, LastCardValidator
│   ├── Detection/                      PairDetection, QuadDetection
│   ├── Phase/                          PhaseResolver, Work, Talent, Chance
│   ├── Pickup/                         PickupResolver
│   ├── SpecialCards/                   SevenHandler, TwoHandler, JackHandler,
│   │                                   PriestHandler
│   ├── Jokers/                         GlassJokerResolver, BlackJokerResolver,
│   │                                   BombJokerResolver, SwitchJokerResolver,
│   │                                   InversionJokerResolver
│   ├── Trump/                          TrumpPlayability, TrumpLock
│   ├── PowerCards/
│   │   ├── WithEffect/                 Effets de pile : hauteurs, cartes à effet, Jokers
│   │   └── WithoutEffect/              Ramassage, Échange de Main, Échange de FaceUp,
│   │                                   Joue !, Don
│   └── Activity/                       TurnTimePolicy, AbsenceTracker
├── Interfaces/                         IGameStateQuery, IGameStateCommand,
│                                       ICardPlayabilityChecker, IPlayerAgent,
│                                       IRandomSource, IGameEventSink
├── Events/                             Un type par événement de la section 4
├── Logs/                               GameLog, GameLogWriter, GameLogReader,
│                                       GameReplayer
└── Services/                           GameOrchestrator, TurnManager, PlayResolver,
                                        DefaultGiftSelector, GameResultCalculator

Assets/Scripts/Bots/                    (C# pur, dépend du Core)
└── RandomBot                           Agent de base, simulation et remplacement

Tools/PsyckoConsole/                    (application console dotnet)
└── PsyckoConsole                       Exécute et simule le Core partagé

Assets/Scripts/Presentation/            (Unity 2D, dépend du Core et des Bots)
├── UI/                                 CardView, ZoneView, PlayerSeatView, GameTableView
├── Controllers/                        GameplayController, InputHandler,
│                                       AnimationController, ReplayController
├── Events/                             GameEventPresenter
├── Models/                             CardSkinDefinition, HumanSelectionState
├── Cosmetics/                          ICosmeticLoadoutProvider,
│                                       LocalCosmeticLoadoutProvider
├── Scenes/                             GameplayLocal.unity
├── Platform/                           IPlatformServices, implémentations Google Play et Steam
└── [Palier 5] Réseau et Serveur dédié  Dossiers/assemblies alors seulement

Assets/Localization/                    Tables de traduction Unity Localization
Assets/Scripts/Progression/             (C# pur, dépend du Core ; vide au Palier 0)
├── Elo/                                EloFormula
├── Leagues/                            League, LeagueResolver
├── Achievements/                       AchievementDefinition, AchievementDetector
├── Unlocks/                            UnlockRule
└── Chat/                               ChatMessageId

Assets/Scripts/Tests/                   Emplacements Unity selon assemblies du Palier 0/3
├── Psycko.Core.Tests
└── Psycko.Bots.Tests
```

Le bloc Réseau/Serveur est volontairement indiqué comme un emplacement futur, pas comme un dossier du Palier 0. L’arborescence de référence fixe la création de ses dossiers et assemblies au Palier 5 (tickets P5-T3 et P5-T9). Les assemblies nommées dans les tickets sont `Psycko.Core`, `Psycko.Bots`, `Psycko.Presentation`, `Psycko.Progression`, `Psycko.Core.Tests` et `Psycko.Bots.Tests`.

### 3.1 Composition du domaine de cartes

- Rangs 3, 4, 5, 6, 7, 8, 9, 10, Prêtre, Valet, Cavalier, Dame, Roi, As, 2.
- Deck normal : 60 cartes de quatre couleurs plus quatre Jokers Verre, Noir, Bombe, Inversion, total 64.
- Deck avec Atouts : 64 cartes, 15 Atouts et Joker Switch, total 80.
- `GameConfig` décrit mode, nombre de joueurs, cartes Main/FaceUp/FaceDown et deck. `MatchType` distingue Classée, Personnalisée et Entraînement. Les valeurs classées viennent de `RankedConfigCatalog` ; elles sont arrêtées après tests de masse. Les parties personnalisées et entraînements utilisent une configuration validée par `GameConfigValidator`.
- `PowerCard` est une zone distincte, absente du deck et de la Main. Les effets de PowerCard sont rangés selon leur effet de pile dans `WithEffect/` et `WithoutEffect/`.

### 3.2 Détail des responsabilités Core

- `IRandomSource` reçoit une graine et sert au mélange, sans lecture d’horloge dans le Core.
- `Rules/Activity/` contient les règles de temps/absence en C# pur ; le chronomètre s’exécute côté serveur ou hôte et fournit le temps écoulé. En entraînement, il tourne sur l’appareil.
- `RulesVersion` est écrit dans l’événement « Début de partie » et l’en-tête du journal. La connexion client/hôte/serveur refuse les versions différentes.
- `GameResultCalculator` calcule l’ordre de sortie, le Psycko et le classement des Absents selon GDD. Le calcul ELO n’est pas dans le Core.
- `PlayResolver` applique l’ordre strict du GDD 5.3 : valider/poser, reconstruction/transition, effets spéciaux/Don, repioche/transition finale, Carré puis Doublon, avancement du tour.

## 4. Catalogue des événements (liste évolutive)

La liste est validée et peut être complétée ou ajustée au fil du codage. Chaque événement alimente Présentation, journal/rejeu et, si applicable, statistiques. Le Core émet identifiants et données, jamais de texte UI.

| Événement | Données décrites | Usage / statistique |
| --- | --- | --- |
| Début de partie | Configuration, type, graine, version des règles | En-tête et rejeu |
| Échange pré-partie | Joueur, cartes échangées | Nombre d’échanges, durée |
| Premier joueur désigné | Joueur | — |
| Coup joué | Joueur, cartes, zone d’origine | Coups par joueur et par partie |
| Ramassage volontaire | Joueur, nombre de cartes | Nombre par joueur/partie |
| Ramassage forcé | Joueur, nombre de cartes, cause | Nombre par joueur/partie |
| Pioche | Joueur, nombre de cartes | Durée Travail |
| Don (7) | Donneur, receveur, expiration ou non | Nombre de Dons |
| Fermeture (2) | Joueur, taille de pile détruite | Nombre par partie |
| Changement de sens (Valet) | Joueur, nouveau sens | Nombre par partie |
| Contrainte Prêtre | Joueur | Nombre par partie |
| Joker joué | Type (Verre, Noir, Bombe, Switch, Inversion), joueur | Nombre par type |
| Doublon | Joueur, joueur sauté | Nombre par partie |
| Carré | Joueur, hauteur, cumul, cartes du dernier coup, nombre de joueurs contributeurs | Nombre, succès |
| Pile détruite | Cause (2, Bombe, Carré), taille | Nombre, taille moyenne |
| Changement de phase | Joueur, phase | Durée de phase |
| Phase finie sur un As | Joueur | Déclenche le proverbe |
| PowerCard jouée | Joueur, effet | Nombre par effet |
| Face Cachée révélée | Joueur, jouable ou non | Taux de réussite en Chance |
| Délai de tour expiré | Joueur, nouveau temps de jeu | Score d’activité |
| Tour joué par RandomBot à la place d’un joueur | Joueur remplacé | Score d’activité |
| Joueur devenu Absent | Joueur, cause (inactivité, déconnexion, abandon) | Absences par partie |
| Joueur reconnecté | Joueur | Absences récupérées |
| Joueur Finished | Joueur, rang, dernière carte, coups joués, coups totaux | Classement, ratio, succès |
| Fin de partie | Classement final (présents, Psycko, Absents), cause d’arrêt | Durée, nombre de tours |

Pour `IGameEventSink`, les événements sont numérotés dans l’ordre et existent en versions publique et privée. Les cartes piochées ou données ne sont visibles qu’à leur propriétaire. La liste reste « À compléter au fil du codage » ; toute évolution de la liste est autorisée conformément à la source Notion.

## 5. Contrats Core ↔ Présentation

| Besoin | Interface | Données/opérations |
| --- | --- | --- |
| Afficher la table | `IGameStateQuery` | Vue propre du joueur, nombre de cartes des autres, FaceUp visibles, pile/pioche, sens, contrainte, phase/statuts et joueur courant |
| Savoir ce qui est jouable | `ICardPlayabilityChecker` | Cartes/coups légaux, cibles valides de Don et PowerCard |
| Envoyer une intention | `IGameStateCommand` | Jouer, ramasser, échanger, prêt, choisir/ jouer PowerCard, donner, abandonner ; réponse acceptée ou identifiant de refus |
| Savoir ce qui est attendu | `IPlayerAgent` | Type de décision attendue, joueur concerné et délai |
| Animer et journaliser | `IGameEventSink` | Événements ordonnés, versions publique et privée |
| Hasard du mélange | `IRandomSource` | Source déterministe à graine, non destinée à la Présentation |

La Présentation ne recalcule jamais une règle : si une information est nécessaire, elle vient d’un contrat. `ICosmeticLoadoutProvider` et `IPlatformServices` sont des contrats de Présentation, hors Core.

## 6. Bots, console et simulation

- `Assets/Scripts/Bots/RandomBot` est le seul bot de base. Il joue un coup légal au hasard, participe aux simulations et remplace un joueur dont le délai expire ou qui est Absent. Bots futurs possibles : `StrategicBot`, `MCTSBot`.
- `Tools/PsyckoConsole/` est une application dotnet, compilant les mêmes fichiers Core. Elle joue entre bots ou bot(s) et humain, prend une configuration et une graine, permet le rejeu, produit les statistiques et les exports CSV.
- Campagnes prévues : jusqu’à un million de parties par mode et configuration candidate ; contrôle d’invariants, détection des blocages/états invalides et mesure du poids JSON brut/compressé.
- Le JSON de simulation est conservé pour les parties exceptionnelles ; les exports tabulaires sont générés par la console.

## 7. Présentation

`Assets/Scripts/Presentation/` est Unity 2D ; elle utilise le Core et les Bots sans y introduire la logique. Le `GameEventPresenter` associe un événement à une animation et une clé de texte. `AnimationController` gère durées et politique bloquante ou parallèle. Le rejeu partage le journal `Core/Logs/` et peut être lu par console ou Présentation.

- UI : `CardView`, `ZoneView`, `PlayerSeatView`, `GameTableView`.
- Contrôleurs : `GameplayController`, `InputHandler`, `AnimationController`, `ReplayController`.
- Modèles : `CardSkinDefinition`, `HumanSelectionState`.
- Cosmétiques : `ICosmeticLoadoutProvider`, puis `LocalCosmeticLoadoutProvider` comme source locale initiale.
- Scène : `GameplayLocal.unity`.
- Tables de traduction : `Assets/Localization/` via Unity Localization. Le package laisse choisir l’emplacement lors de création ; aucun texte affiché en dur.
- Table de Ligue : décoration de base équipée puis habillage de Ligue ; chaque joueur ne voit que l’habillage de sa propre Ligue.
- Écrans évoqués par l’Arborescence : sélection de PowerCard à table, tchat, Options, Succès et Ligue.
- `Presentation/Platform/` contient le contrat `IPlatformServices` (identité, achats, succès) et les implémentations Google Play et Steam.

## 8. Réseau, autorité et flux de données

- Photon Fusion 2.x est la couche extérieure : transporte intentions et vues/états sérialisés ; le Core ne connaît pas Photon. Aucun dossier ni assembly Réseau/Serveur n’est créé avant Palier 5.
- Classé : matchmaking PlayFab, puis session Photon portée par le serveur dédié qui fait autorité. Le serveur exécute les règles et le chronométrage, traite les intentions, garde les informations cachées et n’envoie à chaque client que sa vue.
- Personnalisé : l’appareil du créateur est hôte Photon ; à distance ou dans la même pièce. Pas d’ELO. Si l’hôte quitte, la partie se termine et tous reviennent au menu ; migration d’hôte non retenue pour la première version.
- Entraînement contre bots : Core local sur l’appareil, sans réseau.
- Les parties classées utilisent PlayFab pour comptes, matchmaking, ELO par mode, inventaire et seuils de progression. Le serveur appelle la fonction ELO hébergée par PlayFab ; la fonction calcule et écrit, le client est en lecture seule.
- Tchat : identifiants d’emojis/phrases préécrites via réseau, hors Core ; texte obtenu par table de traduction.
- Plateforme (Android/PC) portée par la session, écrite dans l’en-tête du journal et la fiche de partie ; le Core ne la connaît pas et elle n’est pas affichée aux autres.
- Dossiers/assemblies du réseau et serveur dédié créés au Palier 5. Hébergeur à choisir au Palier 5 : **À trancher**.

## 9. Journaux, CSV et données de partie

### 9.1 Format canonique et conservation serveur

- Un fichier JSON par partie : en-tête puis événements numérotés, identifiants plutôt que textes. JSON est la source ; CSV généré depuis le JSON à la demande.
- Core/Logs : `GameLog`, `GameLogWriter`, `GameLogReader`, `GameReplayer`. Contenu requis : version de règles, configuration, graine, actions, échanges pré-partie, Dons, coups des bots, numéros de tour, zone de départ, causes de ramassage, pioches, identifiants joueurs/cartes.
- Partie classée : JSON compressé stocké sur disque, aucun CSV stocké sur le serveur. Fiche de recherche par partie : identifiant, date/heure, mode, configuration, version, identifiants et pseudos, classement, nombre de coups, cause d’arrêt, marque signalée. Recherche par identifiant, joueur ou date.
- Durée décrite : 30 jours ; une partie signalée par un joueur ou marquée anormale : un an. Durée à confirmer après mesure console du poids (P2-T11). Fiches de partie agrégées distinctes : conservées sans limite dans l’Arborescence.
- Partie personnalisée : journal conservé sur l’appareil de l’hôte, envoyé seulement avec un signalement de bug.

### 9.2 CSV de simulation / export

**Résumé — une ligne par partie, colonnes fixes :**

> Identifiant de partie, date, mode, nombre de joueurs, cartes Main / FaceUp / FaceDown, graine, version des règles, coups totaux, nombre de tours, classement, Psycko, ramassages par joueur, coups par joueur, piles détruites, Carrés, Doublons, Dons, changements de sens, Jokers par type, PowerCards par effet, délais expirés, tours joués par RandomBot, joueurs Absents, durée de la partie, type de partie, plateforme de chaque joueur, cause de l’arrêt, alerte (oui/non et raison).

Les colonnes « par joueur » couvrent le maximum de joueurs et restent vides pour les sièges inoccupés. Pas de coups individuels dans le résumé.

**Détail — une ligne par événement d’une partie choisie :**

> Identifiant de partie, numéro d’événement, numéro de tour, joueur, phase du joueur, événement, cartes, zone d’origine, joueur ciblé, taille de pile après le coup, carte du dessus, contrainte du joueur suivant, pioche restante, sens du jeu, temps écoulé depuis le début (fourni par serveur/hôte), cause (ramassage ou destruction).

La console ou l’interface de tests génère le CSV à partir du JSON ; aucune saisie manuelle.

### 9.3 Fiche de partie et statistiques globales

- À la fin d’une partie classée, le serveur envoie une fiche : colonnes du résumé et compteurs d’événements ; quelques centaines d’octets selon l’Arborescence, conservation sans limite.
- Les fiches servent aux comptes actifs, nombre de parties/mode, événements, durées/coups/tours moyens, absences/abandons et rétention J1/J7/J30. Lecteur à choisir au Palier 5 (P5-T24).
- Personnalisé : comptage global (nombre et mode), sans détail d’événements. Entraînement : fiche gardée localement puis envoyée à la connexion suivante ; agrégée séparément. Simulation console produit des moyennes comparables.

## 10. Progression (hors Core)

`Assets/Scripts/Progression/` : C# pur qui dépend du Core, utilisé par serveur et PlayFab ; dossier vide créé au Palier 0, code écrit au Palier 5.

```text
Progression/
├── Elo/          EloFormula                         (fonction hébergée PlayFab)
├── Leagues/      League, LeagueResolver              (ELO du mode → Ligue)
├── Achievements/ AchievementDefinition, AchievementDetector (lit les événements)
├── Unlocks/      UnlockRule                         (ELO/succès → déblocages)
└── Chat/         ChatMessageId                      (messages par identifiant)
```

- ELO hors Core, formule C# pure, hébergée PlayFab ; ELO et seuils configurables par mode.
- Succès déduits des événements, évalués par serveur à la fin de parties classées terminées ; récompenses cosmétique ou expérience de plateforme, jamais PowerCard. Succès cumulés : compteurs PlayFab, pas Core.
- Ligues : une par mode, seuils réglables dans PlayFab.
- Déblocages autorisés par serveur, jamais depuis l’appareil seul.

## 11. Outils développeurs et cosmétiques d’animation

- Rejeu : journal JSON, lecture/pause/vitesse/pas-à-pas et toutes les mains visibles en outil développeur.
- Recherche en ligne : par identifiant/joueur/date, télécharger JSON, ouvrir rejeu, exporter le CSV détail.
- Statistiques : lire CSV des moyennes filtrable ; exporter le CSV de toutes les parties depuis le lancement à partir des fiches.
- Ces outils ne sont présents que dans `PSYCKO_DEV`. Le dossier `Presentation/DevTools/` est une **proposition** orange dans l’Arborescence ; ne pas considérer sa création comme arbitrée.
- Tout événement a un emplacement d’animation géré par Présentation : animation par défaut gratuite et durée maximale, cosmétique de l’auteur de l’événement visible à tous, politique bloquante ou parallèle. Aucun effet de cosmétique ne ralentit la partie. Familles : Pose, Ramassage, Destruction de pile, Effets de carte, Jokers, Chaînes, PowerCard, Phases et sortie.
- Distribution, pioche, échange pré-partie et premier joueur : animation par défaut seulement ; délai expiré, RandomBot, Absent et reconnexion : sans animation.

## 12. Incertitudes et points à confirmer

- **À trancher :** hébergeur du serveur dédié et responsabilité de création/allocation de session après matchmaking ; comparaison Photon Fusion/Realtime non documentée comme achevée.
- **À trancher :** coût Azure de la fonction ELO et conformité RGPD des durées/pseudonymes/effacement.
- **À trancher :** durée des journaux après mesures console (30 jours ; un an si signalé/anormal demeure la règle provisoire décrite).
- **À trancher :** plafond de coups, seuil d’alerte et réaction lorsqu’il est atteint.
- **À trancher :** illustrations téléchargeables des offres limitées et identifiant Figma.
- **À trancher :** détails de la mise en page commune téléphone/PC, Steam Playtest, seuils ELO, configurations/temps et contenu non réglé, conformément à la page Accueil.
- Contradiction documentaire à signaler : les descriptions des deux decks font état du deck normal 64 et du deck à Atouts 80, mais la phrase Arborescence section 3 décrit `GameConfig` avec « deck de 64 ou 80 cartes » et la Configuration technique dit Total = Atouts + PowerCards + cartes normales sans préciser si PowerCards incluses dans total/deck. Le nombre de cartes du deck est cohérent à 64/80 ; ne pas interpréter les PowerCards comme faisant partie du deck.
