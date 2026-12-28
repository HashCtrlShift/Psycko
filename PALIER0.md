# Palier 0 — Fondations

Plan d'exécution du Palier 0 du projet **Psycko**. Ce fichier est destiné à être copié par ticket comme prompt d'ouverture d'une conversation IA. Règle de travail: **un ticket = une conversation = une branche = une PR = un merge**. Le plan Notion est la source des ID, titres, descriptions, dépendances, critères et statuts; ce document ne les renumérote pas.

## A. Mode d'emploi et état du dépôt

### Utilisation pour une future conversation

1. Choisir un ticket dont les dépendances sont satisfaites. Les P0-T1 à P0-T5 sont marqués terminés dans Notion; leurs notices sont volontairement des comptes rendus courts, pas de nouveaux prompts de travail.
2. Copier intégralement la sous-section « Prompt de démarrage » du seul ticket demandé. Joindre à la conversation les fichiers actuels `CLAUDE.md` et `ARCHITECTURE.md` depuis `C:\Users\raphs\Psycko`.
3. Indiquer le résultat de la vérification de la branche `main` au début du travail. Le clone local peut être plus ancien que l'instantané GitHub de ce document: actualiser le dépôt avant toute modification.
4. L'IA doit lire le code et les fichiers actuels avant d'éditer. Ne pas réécrire ou supprimer silencieusement une divergence. Ne pas élargir le ticket. Si un ticket apparaît terminé ou si les sources ne concordent pas, s'arrêter et rapporter les preuves plutôt que fabriquer un deuxième changement.
5. À la fin: valider localement, ouvrir une PR de portée unique, faire passer la CI, fusionner en squash via GitHub Desktop, puis mettre à jour le statut/titre du ticket Notion juste après le merge.

### Hiérarchie des sources

- **Code livré** prévaut sur Notion lorsqu'ils diffèrent.
- `CLAUDE.md` prévaut sur Notion pour les règles verrouillées.
- Notion conserve le plan de travail et les décisions de référence; `ARCHITECTURE.md` décrit la structure, les chemins, noms et contrats.
- Ne pas corriger silencieusement de divergence; la signaler et mettre à jour Notion après le merge.
- `v0-legacy` est une archive: ne jamais le fusionner. Ne pas réutiliser un numéro supprimé/réservé.

### Instantané GitHub de `main` observé pour ce plan

- Dépôt: `HashCtrlShift/Psycko`, branche `main`, commit observé `4b522e73901171c4d7b9ad628579a00c61c49b80`; branche signalée protégée.
- La racine contient bien `CLAUDE.md` et `ARCHITECTURE.md` (les tailles déclarées par GitHub correspondent aux fichiers transmis pour lecture: 22 802 et 23 501 octets). Elle contient notamment `.editorconfig`, `.gitattributes`, `.gitignore`, `Assets/`, `Packages/`, `ProjectSettings/` et `PsyckoCloneTest.slnx`.
- **Présents sur `main`**: `Assets/_Recovery.meta` et `PsyckoCloneTest.slnx`. Ce sont les deux restes à vérifier pour P0-T4; ne pas conclure qu'ils sont supprimés.
- `Assets/` contient surtout des assets de gabarit URP/Input System, `Assets/Settings/` et `Assets/csc.rsp`; l'arbre récursif observé ne montre pas les dossiers attendus `Assets/Scripts/Core/`, `Bots/`, `Presentation/`, `Progression/`, `Tests/` ni `Tools/PsyckoConsole/` à l'intérieur d'Assets.
- Tags: `v0-legacy` existe. Branches recensées: `main` (protégée), `V0-legacy`, `feature/p0-t5-reglages-unity-git`, `p0-nettoyage-restes`, `reset-structure`. Les trois branches autres que `main` ne prouvent pas à elles seules une fusion. Aucune autre étiquette de version n'a été retournée.
- L'arbre de `main` ne présentait pas de `.github/workflows/` ou de fichier de CI dans la liste consultée; la CI de P0-T8 est donc à vérifier/créer, pas à présumer opérationnelle.
- Cette vérification est un instantané; avant d'agir, mettre à jour `main` depuis GitHub Desktop et recontrôler les fichiers concernés.

## B. Rappel court des règles globales

- **Couches**: Domain = modèles immuables, C# pur, sans dépendance; Rules = métier pur, dépend de Domain; Interfaces = contrats Core ↔ Bots ↔ Présentation. Core ne référence ni `UnityEngine`, ni Photon, ni UI. Bots dépend du Core seulement. Présentation affiche l'état du Core, envoie les intentions et traite les événements, sans refaire les règles. Progression est un assembly C# pur dépendant du Core, avec dossier créé vide au Palier 0.
- Une Assembly Definition par couche: `Psycko.Core`, `Psycko.Bots`, `Psycko.Presentation`, `Psycko.Progression`, `Psycko.Core.Tests`, `Psycko.Bots.Tests`. Les dossiers/assemblies Réseau et Serveur dédié attendent le Palier 5.
- **Conventions**: un fichier par responsabilité métier, noms explicites, modèles immuables; pas de texte d'interface dans Core; format commun `.editorconfig`. Console dotnet dans `Tools/PsyckoConsole/`, utilisant les mêmes fichiers Core que Unity.
- **Tests**: cible générale = NUnit EditMode et Unity Code Coverage. Pas de tests NUnit de règles pendant le Core/Bots; ils arrivent au Palier 3. Palier 0 ne doit pas inventer un test de règle. Le Core/Bots doit être C# pur.
- **Unity/Git**: même Unity 6000.3.19f1 LTS pour l'équipe; Visible Meta Files, Force Text, métadonnées `.meta` versionnées, `.gitignore` Unity, Git LFS pour images/audio/PSD/vidéos, UnityYAMLMerge, `.editorconfig` partagé.
- **Flux**: branche séparée par ticket, patron retenu `feature/p0-tN-nom-court` d'après `CLAUDE.md` et la page Tickets des Paliers; la Configuration technique 9.4 donne un exemple différent (`P1-T03-comparaison-hauteurs`), écart noté en E. `main` protégée, pas de push direct. PR liée au ticket; merge squash. GitHub Desktop pour branches, commit/push/PR/merge; VS Code pour édition/terminal. Le ticket Notion est mis à jour immédiatement après chaque merge.
- **Commit**: aucune convention de message de commit plus précise n'a été retrouvée dans les sources consultées. Format proposé, à confirmer: `P0-TN: verbe bref à l'infinitif`. Les intitulés de tickets, eux, restent exacts.

## C. Synthèse du Palier 0

| ID | Titre exact Notion | Statut Notion | Dépendances | Livrable / validation principale |
|---|---|---|---|---|
| P0-T1 | ✅ Clôturer la Phase V1 dans Notion | ✅ Terminé | Aucun | Décisions bloquantes du Core levées; source de statut à réconcilier avec les questions encore cochées sur la page racine. |
| P0-T2 | ✅ Réécrire `CLAUDE.md` | ✅ Terminé | P0-T1 | Règles GDD V1 relues et verrouillées dans le fichier racine. |
| P0-T3 | ✅ Écrire `ARCHITECTURE.md` | ✅ Terminé | P0-T1 | Architecture en racine, identique à Notion selon le critère du ticket. |
| P0-T4 | ✅ Nettoyer le dépôt | ✅ Terminé (à vérifier sur `main`) | P0-T3 | `main` sans ancien code; dossiers de base créés; tag intact. Écart: deux fichiers/dossiers attendus comme restes sont encore présents et les nouveaux dossiers n'apparaissent pas dans l'arbre. |
| P0-T5 | ✅ Réglages Unity pour Git | ✅ Terminé (preuve partielle) | P0-T4 | Unity/Git réglé, clone propre, `.editorconfig`; branche portant ce nom présente mais pas de preuve de merge dans la liste de branches. |
| P0-T6 | Assembly Definitions |✅ Terminé (preuve partielle) | P0-T4 | Six `.asmdef` aux frontières de couches; Core isolé du moteur. | Les `.asmdef` de tests n'ont pas été implémentés |
| P0-T7 | Compilation du Core hors Unity | Build local validé (SDK 10.0.404), PR/merge en attente | P0-T6 | Projet dotnet Core/Bots et squelette console partageant les sources; `dotnet build` vide réussi. |
| P0-T8 | Intégration continue | À faire | P0-T7 | GitHub Actions compile Core et exécute le squelette console sur chaque PR; test PR concluant. |
| P0-T9 | Règles d'équipe GitHub | À faire | P0-T4 | Protection de `main`, PR obligatoire, modèles et tableau GitHub Projects; développeur invité. |
| P0-T10 | Cadre légal et aides | À faire | Aucun | Accord/rôles/revenus/droits, point statut, contacts Région Nouvelle-Aquitaine et CCI; accord écrit non bloquant pour le Palier. |
| P0-T11 | Deux applications : cadre | À faire | P0-T5 | Symbole `PSYCKO_DEV`, deux profils/identifiants et choix d'environnement réservé à l'appli développeur. |
| P0-T12 | Format du journal de partie | À faire | P0-T1 | En-tête et ligne d'événement JSON, fiche de recherche, deux CSV et conservation validés. |

## D. Tickets, dans l'ordre d'exécution

Ordre conseillé respectant les dépendances: les tickets indépendants P0-T10 et P0-T12 peuvent être entrepris séparément; P0-T6 → T7 → T8, et P0-T9 après T4, P0-T11 après T5. Les numéros décrivent les identifiants, pas un ordre absolu. En présence des écarts déjà constatés pour les tickets cochés, traiter d'abord leur vérification et l'actualisation de Notion; ne pas faire passer artificiellement un ticket dépendant à « terminé ».

### P0-T1 — ✅ Clôturer la Phase V1 dans Notion

**Statut Notion:** coché. **Compte rendu bref (ticket terminé):** Notion affirme que noms de fichiers, liste d'événements et plan de tickets sont validés et que les commentaires restants de la section 0 sont jugés non déterminants; critère: aucune question bloquante pour le Core. Aucune action de code à ajouter dans ce plan.

**Écart à traiter:** la page racine Notion continue de présenter « Questions bloquantes » et son point 0.1 sur la déconnexion pendant l'échange pré-partie comme non coché, tout en affichant une réflexion verte. Ce statut ne s'aligne pas clairement avec le ticket coché. Ne pas modifier Notion ici (plan en lecture seule); signaler au propriétaire pour réconciliation avant d'invoquer ce ticket comme preuve que la section est vide.

### P0-T2 — ✅ Réécrire `CLAUDE.md`

**Statut Notion:** coché. **Compte rendu bref:** Notion dit que `CLAUDE.md` décrit les règles GDD V1 (decks, Atouts, Jokers, PowerCards, frontière réseau/affichage, tests plus tard) et qu'il a été relu/verrouillé. Le fichier est bien à la racine de `main`. N'apporter aucune réécriture sans ticket distinct et preuve d'écart.

### P0-T3 — ✅ Écrire `ARCHITECTURE.md`

**Statut Notion:** coché. **Compte rendu bref:** fichier présent à la racine de `main`; contenu du fichier d'entrée est structuré comme une arborescence et spécifie les couches/dossiers. Le critère Notion « identique à Notion » ne peut être entièrement vérifié à partir des extraits consultés: le ticket reste coché mais il n'y a pas ici de comparaison exhaustive ligne à ligne de la page Arborescence. Ne pas réécrire sans ticket.

### P0-T4 — ✅ Nettoyer le dépôt

**Statut Notion:** coché. **Compte rendu bref:** l'existence de `v0-legacy` est confirmée; néanmoins `Assets/_Recovery.meta` et `PsyckoCloneTest.slnx` sont encore visibles sur `main`, et les répertoires `Assets/Scripts/{Core,Bots,Presentation,Progression,Tests}` ainsi que `Tools/PsyckoConsole/` ne figurent pas dans l'arbre retourné. Cela contredit au moins en partie le résultat attendu après nettoyage. Notion mentionne que les dossiers doivent être créés et que `main` ne garde aucun ancien code. Le statut coché doit être réconcilié; ne pas supprimer de fichier sur cette seule observation.

### P0-T5 — ✅ Réglages Unity pour Git

**Statut Notion:** coché. **Compte rendu bref:** la racine de `main` contient `.gitignore`, `.gitattributes`, `.editorconfig`; une branche `feature/p0-t5-reglages-unity-git` existe, mais seule la branche `main` est protégée dans la réponse branches. Impossible de confirmer depuis les seuls noms que les réglages Unity, Git LFS, UnityYAMLMerge, le clone neuf et le merge ont été testés. Ne pas recommencer le ticket sans vérifier le commit/PR et les réglages réels.

### P0-T6 — ✅ Assembly Definitions

**Titre exact Notion:** `Assembly Definitions`.

**Objectif.** Créer une frontière d'assembly par couche, fidèle à `CLAUDE.md`/`ARCHITECTURE.md`, qui empêche les dépendances inverses et notamment une référence du Core à Unity.

**Prérequis.** P0-T4; actualiser `main`; dossiers cibles présents ou leur création confirmée. Le dépôt observé n'affichait pas ces dossiers, malgré le statut T4 coché. Si le nettoyage n'a pas effectivement introduit la structure, s'arrêter pour réconciliation du ticket T4 plutôt que de le contourner en créant une structure concurrente.

**Périmètre.** Créer les six Assembly Definition Files exacts: Core sans référence moteur, Bots référencée vers Core seulement, Presentation vers Core/Bots, Progression C# pur vers Core, Core.Tests vers Core, Bots.Tests vers Bots/Core. La validation exigée par Notion: un `using UnityEngine` dans Core fait échouer sa compilation. Pour que les tests de frontière soient crédibles, utiliser la validation d'assembly/compilation Unity, pas un simple commentaire. Les tests ne comportent pas ici de tests de règles.

**Hors périmètre.** Écrire du gameplay, des contrats métier, des tests NUnit de règles, activer la suite de tests du Palier 3, créer Réseau/Serveur, référencer Photon/PlayFab, déplacer des assets ou modifier le gabarit Unity.

**Fichiers à créer/modifier** (chemins proposés d'après `ARCHITECTURE.md`; confirmer l'arborescence de P0-T4 avant création):
- `Assets/Scripts/Core/Psycko.Core.asmdef`
- `Assets/Scripts/Bots/Psycko.Bots.asmdef`
- `Assets/Scripts/Presentation/Psycko.Presentation.asmdef`
- `Assets/Scripts/Progression/Psycko.Progression.asmdef`
- `Assets/Scripts/Tests/Psycko.Core.Tests/Psycko.Core.Tests.asmdef`
- `Assets/Scripts/Tests/Psycko.Bots.Tests/Psycko.Bots.Tests.asmdef`
- Créer les dossiers parents manquants uniquement si cela est cohérent avec le résultat attendu du T4; Unity créera/nécessitera les `.meta` correspondants. Les valeurs exactes `references`, `includePlatforms`, `optionalUnityReferences` des assemblies de tests sont à déterminer par inspection du format Unity du projet (**proposé**), sans ajouter de package de test dans ce ticket.

**Étapes pas à pas.**
1. Dans GitHub Desktop, choisir le dépôt Psycko, `Fetch origin`, puis `Current Branch` → `main` → `Pull origin`; vérifier que le répertoire local affiché est `C:\Users\raphs\Psycko`.
2. Examiner les dossiers existants dans l'Explorateur et dans VS Code. En PowerShell intégré à VS Code, depuis la racine: `git status --short --branch`; `Get-ChildItem Assets -Force`; `Get-ChildItem Assets\Scripts -Recurse -Force` (si existe). Relever les absences avant toute création.
3. Si T4 n'a pas livré l'arborescence prévue, ne pas prendre ce ticket pour substitut: rapporter le mismatch et demander correction/validation. Sinon créer les six `.asmdef` seulement.
4. Ouvrir le projet dans Unity 6000.3.19f1; attendre l'import. Vérifier les références effectives dans l'inspecteur ou en lisant les JSON. Le Core ne référence aucun framework Unity.
5. Tester l'interdiction: temporairement injecter un fichier sentinelle contenant `using UnityEngine;` dans un répertoire Core, déclencher compilation et constater l'erreur de référence; supprimer le fichier sentinelle sans le committer; recompiler proprement. Utiliser `try/finally` ou vérifier l'onglet Changes pour s'assurer que le fichier temporaire n'est pas resté.
6. S'assurer que les six noms et dépendances correspondent exactement à l'architecture, et que Unity n'a pas régénéré des assets non voulus. Vérifier `git status`.
7. GitHub Desktop: `Current Branch` → `New Branch`, nom `feature/p0-t6-assembly-definitions`; valider qu'elle part de `main`. (Si la branche doit être créée avant les changements, faire cette étape après mise à jour main et avant édition.)
8. Revoir uniquement les changements du ticket, inscrire le commit proposé `P0-T6: créer les assemblies`, puis `Commit to feature/p0-t6-assembly-definitions`. Cliquer `Publish branch`, puis `Preview Pull Request`/`Create Pull Request` dans GitHub Desktop; relier la PR au ticket P0-T6; attendre vérifications et revue avant squash-merge. Pas de push direct sur main.

**Tests NUnit attendus.** Aucun test NUnit de règle n'est demandé. Test de structure/compilation Unity, et test négatif temporaire du `using UnityEngine` dans Core selon le critère du ticket. Si le projet expose un test technique automatisé, ne pas inventer une suite métier; décrire le contrôle effectué.

**Critères d'acceptation**
- [x] Les six assemblies sont présentes, nommées correctement, chaque couche étant isolée.
- [ ] Core n'a pas de référence au moteur; compilation d'un `using UnityEngine` placé temporairement dans Core échoue bien pour la raison de référence.
- [x] Bots dépend uniquement de Core; Progression est C# pur et dépend uniquement du Core; Présentation dépend des contrats/couches prescrites.
- [ ] Assemblies tests référencent les couches autorisées, sans introduire de tests de règles avant le Palier 3.
- [x] Aucune couche Réseau/Serveur n'a été créée; Unity ouvre/importe sans erreur résiduelle.
- [x] PR unique, CI verte si active, merge squash uniquement après revue.

**Validation locale.** Unity: attendre la fin de compilation; aucune erreur après retrait de la sentinelle; vérifier au moins l'assembly Core et les références dans les JSON. VS Code terminal: `git status --short --branch`. Ne pas lancer `dotnet build` comme critère de ce ticket (P0-T7 le configure).

**Branche + commit + merge.** Branche `feature/p0-t6-assembly-definitions`; message proposé (convention à confirmer): `P0-T6: créer les assemblies`. Dans GitHub Desktop publier la branche, créer une PR reliée au ticket, vérifier statut CI et revue, puis merge squash. Ne pas cliquer « Update branch » ou résoudre des conflits en élargissant le périmètre sans examiner les différences.

**Mise à jour Notion après merge.** Ajouter ✅ devant `Assembly Definitions` et une note brève indiquant les six assemblies, validation Unity de la frontière Core et SHA/PR si votre pratique le prévoit. Aucun changement de description/source du ticket sans accord. (Cette mise à jour est une étape de la conversation future; ce document n'effectue aucune modification Notion.)

**Prompt de démarrage**

> Je travaille uniquement sur Psycko, ticket P0-T6 « Assembly Definitions ». Je suis développeur solo, débutant Git; Windows, dépôt `C:\Users\raphs\Psycko`, Unity 6000.3.19f1, VS Code et GitHub Desktop. Lis les `CLAUDE.md` et `ARCHITECTURE.md` joints, puis inspecte l'état actuel de `main` et le code avant de modifier quoi que ce soit. L'objectif est de créer les assemblies `Psycko.Core`, `Psycko.Bots`, `Psycko.Presentation`, `Psycko.Progression`, `Psycko.Core.Tests`, `Psycko.Bots.Tests` aux chemins d'architecture, avec dépendances unidirectionnelles; le Core sans référence Unity. Dépendance: P0-T4. Le dépôt observé précédemment ne montrait pas encore les répertoires/scripts attendus et contenait encore `Assets/_Recovery.meta` et `PsyckoCloneTest.slnx`; si cet écart existe toujours, arrête-toi, ne supprime rien et explique la preuve avant de poursuivre. N'écris aucune règle de jeu ni test NUnit métier; ne crée ni Réseau ni Serveur. Explique les changements, fais vérifier l'échec temporaire d'un `using UnityEngine` dans Core sans laisser le fichier sentinelle, puis guide-moi pas à pas pour la validation Unity, branche `feature/p0-t6-assembly-definitions`, PR et merge squash dans GitHub Desktop. Un commit format proposé est `P0-T6: créer les assemblies`; marque-le comme proposition, car les sources ne fixent pas de convention de message. Après merge, rappelle-moi de cocher le ticket dans Notion. Ne prétends pas l'avoir fait.

### P0-T7 — ✅ Compilation du Core hors Unity

**Titre exact Notion:** `Compilation du Core hors Unity`.

**Statut.** Build local validé sous Windows (SDK .NET 10.0.404), PR/merge en attente. Core et Bots ne contiennent encore aucun fichier `.cs` : le build ne valide que la structure des projets et leurs références; à relancer dès le premier fichier Core.

**Objectif.** Établir un projet dotnet du Core et des Bots qui compile exactement les mêmes fichiers C# que Unity, et un squelette de `PsyckoConsole`; `dotnet build` doit réussir sur un projet encore vide.

**Prérequis.** P0-T6 fusionné; P0-T7 ne commence pas si les références des assemblies ne sont pas validées. Le Core demeure pur C#.

**Périmètre.** Projet(s) SDK-style .NET minimal(aux) référençant les sources partagées sans copier le code; squelette console sous `Tools/PsyckoConsole/`; build vérifiable sur Windows par `dotnet build`. Cibles verrouillées : Core et Bots en `netstandard2.1`, console en `net10.0`, `LangVersion` 9.0 dans les trois projets; SDK requis : .NET 10. La console vit à la racine du dépôt, jamais sous `Assets/`. Aucun gameplay n'est ajouté.

**Hors périmètre.** RandomBot ou logique de simulation, règles de jeu, tests NUnit, journal/rejeu, CLI complète, CI (P0-T8), Unity réseau/Photon, et duplication indépendante des sources Core.

**Fichiers à créer/modifier** (chemins proposés, à ajuster seulement pour suivre le dépôt déjà établi):
- `Tools/PsyckoConsole/PsyckoConsole.csproj`
- `Tools/PsyckoConsole/Program.cs` (squelette de démarrage minimal; aucune simulation inventée)
- `Tools/PsyckoConsole/Core/Psycko.Core.csproj`
- `Tools/PsyckoConsole/Bots/Psycko.Bots.csproj`
- Supprimer `Assets/Tools.meta` et `Assets/Tools/PsyckoConsole.meta` (dossier vide hérité; la console ne doit pas être sous `Assets/`).
- `Tools/PsyckoConsole/README.md` (**proposé**, instructions d'exécution pour le développeur novice, si l'équipe souhaite versionner cette aide)
- Si nécessaire, `Directory.Build.props` ou projet Core dotnet sous `Tools/` (**proposé** seulement si une séparation de projets est nécessaire; ne pas dupliquer les fichiers sources).

**Étapes pas à pas.**
1. Mettre à jour `main` avec GitHub Desktop; confirmer P0-T6 dans le graphe et ouvrir le projet Unity en version verrouillée.
2. Ouvrir VS Code sur `C:\Users\raphs\Psycko`; terminal PowerShell, puis `git status --short --branch`; créer la branche via GitHub Desktop: `feature/p0-t7-core-hors-unity`.
3. Inspecter `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, les `.asmdef`, `csc.rsp` et toute config dotnet existante. Déterminer une version cible .NET qui permet la compilation de C# pur; consigner l'hypothèse dans PR si les documents ne prescrivent pas la cible.
4. Créer le `.csproj` qui inclut par lien/glob les sources C# de `Assets/Scripts/Core` et, selon la conception de la solution, `Assets/Scripts/Bots`; ne pas recopier les `.cs`. Maintenir les références séparées comme en Unity. Les sources Unity spécifiques ne doivent pas apparaître dans les assemblies Core/Bots.
5. Ajouter le projet squelette de console sous `Tools/PsyckoConsole/`. Garder `Program.cs` neutre; si l'inclusion du Core vide cause une commande vide, c'est attendu. Aucune dépendance Unity, Photon ou PlayFab.
6. Dans le terminal VS Code (racine du dépôt), lancer `dotnet --info` si nécessaire pour vérifier le SDK installé, puis `dotnet build Tools\PsyckoConsole\PsyckoConsole.csproj`. Résoudre seulement les incompatibilités de build du ticket; ne pas ajouter de règles pour « faire du contenu ».
7. Si `dotnet build` génère `bin/` ou `obj/`, vérifier qu'ils sont ignorés par `.gitignore`; ne pas ajouter les artefacts. Dans Unity, forcer recompilation/observer que les mêmes fichiers restent compilables dans les assemblies.
8. GitHub Desktop, onglet Changes: contrôler le `.csproj`, les sources et exclusions; commit proposé `P0-T7: compiler le Core hors Unity`; `Publish branch` puis PR liée à P0-T7. Faire passer la CI après P0-T8 lorsqu'elle existe, obtenir revue et merge squash.

**Tests NUnit attendus.** Aucun. Validation = compilation `dotnet build`; la console ne contient pas encore de simulateur.

**Critères d'acceptation**
- [x] La console est à `Tools/PsyckoConsole/` et peut être compilée depuis un clone frais suivant les étapes fournies.
- [x] Le projet dotnet pointe sur les sources Core/Bots communes, sans en faire une copie parallèle.
- [x] `dotnet build Tools\PsyckoConsole\PsyckoConsole.csproj` réussit sur le squelette vide, sans erreur ni avertissement pertinent.
- [x] Pas de référence à Unity/Photon/PlayFab dans Core/Bots dotnet; aucun code de jeu ajouté.
- [x] Les artefacts `bin/obj` ne sont pas suivis par Git.
- [x] Une PR de portée unique est relue et squash-merge après validation.

**Validation locale.** Depuis le répertoire racine, `dotnet build Tools\PsyckoConsole\PsyckoConsole.csproj`; contrôler code de sortie 0. Ouvrir Unity, attendre la compilation et confirmer que la création du projet dotnet n'a pas perturbé ses assemblies. `git status --short --branch` ne doit afficher que les changements attendus.

**Branche + commit + merge.** `feature/p0-t7-core-hors-unity`; commit proposé `P0-T7: compiler le Core hors Unity`. Dans GitHub Desktop: Publish branch → Preview/Create Pull Request → lier P0-T7 → attendre CI/revue → squash merge.

**Mise à jour Notion après merge.** Cocher le titre P0-T7; indiquer le chemin du projet, la cible .NET retenue et la commande exacte réussie. Cibles retenues : `netstandard2.1` (Core/Bots), `net10.0` (console), `LangVersion` 9.0.

**Prompt de démarrage**

> Exécute uniquement le ticket P0-T7 « Compilation du Core hors Unity ». Contexte: Psycko, développeur solo novice en Git, Windows, repo `C:\Users\raphs\Psycko`, Unity 6000.3.19f1, VS Code et GitHub Desktop. Lis les fichiers joints `CLAUDE.md` et `ARCHITECTURE.md`, puis inspecte `main`, les asmdef et toute config avant d'écrire. P0-T6 doit être fusionné. Crée le squelette dotnet de `Tools/PsyckoConsole/` qui compile les fichiers Core/Bots déjà partagés avec Unity, sans copier les sources, et fais réussir `dotnet build` sur un projet vide. Le SDK/TFM n'est pas fixé par les sources consultées: déduis une valeur compatible du projet, explicite-la comme proposition et n'augmente pas arbitrairement la cible. Pas de règles de jeu, RandomBot, tests NUnit, réseau ni simulation. Guide-moi en PowerShell pour vérifier `ProjectVersion.txt`, créer la branche `feature/p0-t7-core-hors-unity`, lancer le build et éliminer `bin/obj` du suivi. Propose le commit `P0-T7: compiler le Core hors Unity` sans prétendre que ce format est verrouillé; guide la PR et le squash-merge via GitHub Desktop, puis rappelle la mise à jour Notion.

### P0-T8 — Intégration continue

**Titre exact Notion:** `Intégration continue`.

**Objectif.** GitHub Actions doit compiler le Core et exécuter le squelette console à chaque Pull Request; une PR de test doit démontrer qu'un workflow se déclenche.

**Prérequis.** P0-T7 fusionné; projet console réellement compilable. P0-T9 protège `main`, mais n'est pas la dépendance indiquée par Notion.

**Périmètre.** Workflow GitHub Actions sur PR, build déterministe du projet dotnet, retour de statut visible dans la PR. Le ticket promet aussi « exécution de la console »; respecter le contrat sans simuler de partie (la console reste vide en P0). Gestion des chemins de workflow GitHub, permissions minimales et commande documentée.

**Hors périmètre.** NUnit/Code Coverage (Palier 3), déploiement, publication, builds mobiles/Unity si la plateforme GitHub ne peut les exécuter sans licence; secrets de production, simulation de masse, modification gameplay.

**Fichiers à créer/modifier** (chemins proposés):
- `.github/workflows/ci.yml`
- `.github/README.md` (**proposé**, seulement si une note d'exploitation est utile; ne pas créer si workflow auto-documenté)
- Eventuellement `.gitignore` si les résultats de build sont produits dans un nouveau répertoire, après vérification des règles existantes.

**Étapes pas à pas.**
1. Avec GitHub Desktop, mettre à jour `main`; confirmer P0-T7 dans l'historique et localement refaire `dotnet build Tools\PsyckoConsole\PsyckoConsole.csproj`.
2. Créer `feature/p0-t8-integration-continue` depuis `main`; ouvrir VS Code sur la racine.
3. Créer un workflow GitHub Actions qui se déclenche au minimum sur `pull_request` vers `main` et, utilement, push de branches de travail. Utiliser une version .NET établie dans P0-T7; aucune version non compatible ne doit être présumée.
4. Workflow en étapes lisibles: checkout, installation SDK compatible (avec version exacte justifiée par `.csproj` / `global.json` s'il existe), build de la console/Core, exécution du binaire/console sur le scénario vide qui se termine normalement. Une commande `dotnet run --project Tools/PsyckoConsole/PsyckoConsole.csproj --no-build` peut démontrer le lancement si le `Program.cs` en est capable; si la console attend des paramètres, définir le code de sortie neutre conforme à son squelette, pas un simulateur.
5. Restriction proposée: permissions minimales `contents: read`; pas de secrets ni action de publication. Utiliser une version stable d'actions standard et éviter le `latest` flottant (**proposé**).
6. Créer la PR de la branche. Pour prouver le déclenchement, observer dans GitHub l'onglet Checks/Actions de la PR; modifier si besoin et pousser la mise à jour de la branche par GitHub Desktop.
7. Pour éprouver l'échec, éventuellement utiliser une modification fautive temporaire dans une branche de test distincte uniquement si elle reste hors merge; ne pas fusionner de workflow rouge. Le ticket demande une PR de test, la propre PR avec run vert suffit pour prouver le déclenchement et statut.
8. GitHub Desktop: Changes limité au workflow/aux fichiers associés; commit proposé `P0-T8: ajouter la CI`; `Publish branch`, créer PR liée, vérifier run vert, squash-merge.

**Tests NUnit attendus.** Non applicables; pas de suite NUnit en Palier 0. Test attendu = une Pull Request déclenche effectivement le workflow et sa compilation/exécution console réussit.

**Critères d'acceptation**
- [ ] Le workflow se déclenche à chaque Pull Request vers `main`.
- [ ] Il construit le Core/console dotnet avec la même cible que P0-T7 et exécute le squelette console sans simulation.
- [ ] Une PR de test a un statut Checks/Actions visible et vert; les erreurs font échouer le workflow.
- [ ] Pas de secrets, tests NUnit prématurés, actions de déploiement ou dépendances de jeu ajoutées.
- [ ] Le workflow a des permissions minimales et versions d'outils/actions identifiables (**proposé**).
- [ ] PR unique fusionnée en squash.

**Validation locale.** Exécuter les commandes CI localement: `dotnet build Tools\PsyckoConsole\PsyckoConsole.csproj` et la même commande d'exécution que le workflow. Puis confirmer sur GitHub l'exécution déclenchée par PR; une validation locale seule ne suffit pas au critère « Une PR de test déclenche la CI ».

**Branche + commit + merge.** `feature/p0-t8-integration-continue`; commit proposé `P0-T8: ajouter la CI`. GitHub Desktop: publier branche, ouvrir PR liée à P0-T8, inspecter Checks, attendre statut vert/revue, merge squash.

**Mise à jour Notion après merge.** Cocher le titre P0-T8 et noter le workflow, le déclencheur PR et la preuve de run réussi. Indiquer que NUnit et couverture restent au Palier 3.

**Prompt de démarrage**

> Réalise uniquement P0-T8 « Intégration continue » pour Psycko. Contexte développeur solo novice Git, Windows `C:\Users\raphs\Psycko`, Unity 6000.3.19f1, VS Code/GitHub Desktop; consulte les deux documents joints et inspecte la branche `main` avant modification. P0-T7 doit être fusionné et le projet console vide doit compiler. Crée une GitHub Action qui sur chaque PR vers main compile le Core partagé/dotnet et exécute le squelette `Tools/PsyckoConsole/`; le critère est qu'une PR de test déclenche un run visible. La console ne simule pas encore de partie. Aucun NUnit/couverture (ce sera Palier 3), aucun secret ou déploiement. Reprends le TFM/SDK de P0-T7 plutôt que d'en inventer un. Le chemin `.github/workflows/ci.yml`, les permissions minimales et épinglages d'actions sont des choix opérationnels proposés, à signaler. Guide-moi depuis la création de `feature/p0-t8-integration-continue` jusqu'au run sur la PR et au squash-merge via GitHub Desktop; propose `P0-T8: ajouter la CI` comme message, non comme convention officielle. Après merge, rappelle la mise à jour Notion.

### P0-T9 — Règles d'équipe GitHub

**Titre exact Notion:** `Règles d'équipe GitHub`.

**Objectif.** Mettre en place `main` protégée, PR obligatoire, modèles de ticket et de PR, tableau GitHub Projects et inviter le compte de l'ami développeur.

**Prérequis.** P0-T4. `main` apparaît déjà protégée dans l'instantané; ne pas assouplir cette protection. Le compte à inviter n'est pas fourni dans les sources; le demander au propriétaire, ne pas deviner son identifiant.

**Périmètre.** Vérifier/configurer les contrôles de branche compatibles avec compte/repo, créer les templates sur le repo, configurer un board de projet approprié et inviter le compte autorisé. Des réglages GitHub (protection, membres, Projects) sont persistants et modifient l'accès: demander confirmation explicite au propriétaire avant l'invitation ou toute modification d'accès. L'invitation est explicitement voulue par le ticket, mais son identifiant doit être confirmé.

**Hors périmètre.** Changer l'historique, supprimer branches/tags, autoriser push direct, ajouter un compte non confirmé, coder des workflows, modifier code Unity, ajouter des collaborateurs externes par supposition.

**Fichiers à créer/modifier** (chemins de dépôt proposés; les paramètres du board sont gérés dans GitHub):
- `.github/ISSUE_TEMPLATE/bug_report.yml` (**proposé**)
- `.github/ISSUE_TEMPLATE/task.yml` (**proposé**)
- `.github/PULL_REQUEST_TEMPLATE.md`
- Aucun fichier versionné pour les règles branch/board/invitation (configurations GitHub à capturer dans le compte propriétaire, pas secrets dans le repo).

**Étapes pas à pas.**
1. Mettre à jour le dépôt. Confirmer l'identité du propriétaire et le nom exact/handle GitHub de l'ami à inviter; si non disponible, faire les réglages et laisser l'invitation en attente, ne pas inventer.
2. Vérifier `Settings → Rules → Rulesets` (ou protection de branche selon l'interface disponible) pour `main`. L'instantané confirme `protected: true`; vérifier les exigences effectives: PR requise, pas de push direct, protections compatibles avec la CI P0-T8. Ne pas activer un nombre obligatoire d'approbations impossible au solo-dev sans convenir du mécanisme; Notion dit PR obligatoire et « relue par l'autre développeur » dans les règles générales, il faut donc inviter ce développeur.
3. Vérifier les réglages actuels avant changement; demander confirmation du propriétaire si le changement impacte droits, approbations requises ou accès. Documenter l'état et ne pas rendre `main` moins protégée.
4. Créer une branche `feature/p0-t9-regles-equipe-github`; ajouter un modèle simple de bug et tâche avec titre/description/reproduction/critères/dépendances/tests; modèle PR demandant ticket lié, périmètre, tests, checklist, captures si UI. Ces chemins/formulaires sont **proposés**, car Notion ne fixe pas leur schéma exact.
5. Dans GitHub, créer un GitHub Project lié au repo (board simple, items tickets/PR, colonnes de statut). Proposer `À faire / En cours / En revue / Terminé` (**proposé**); utiliser Project v2 et éviter des champs obligatoires inutiles.
6. Dans `Settings → Collaborators and teams`, inviter le handle explicitement confirmé, avec rôle minimal adapté au travail; envoyer l'invitation, vérifier qu'elle apparaît en attente. Ne pas partager de jeton ou mot de passe.
7. Créer une PR de test non risquée, vérifier qu'une tentative de push direct sur `main` n'est pas nécessaire pour démontrer le refus. Règle de protection doit être prouvée par configuration, pas par poussée destructive.
8. Commiter les deux templates uniquement: message proposé `P0-T9: ajouter les modèles GitHub`; publier la branche, PR, CI/revue, squash-merge. Board et protection changent via interface GitHub; après vérification consigner l'état dans la PR (sans exporter données privées).

**Tests NUnit attendus.** Aucun. Vérifications: présence des templates et paramètres GitHub; CI de PR; pas de push test risqué sur main.

**Critères d'acceptation**
- [ ] `main` protégée, PR obligatoire, poussée directe refusée par la règle effective; ne pas se fier au seul libellé de branche.
- [ ] Modèle de ticket et de PR accessibles au moment de créer les éléments.
- [ ] Tableau GitHub Projects créé et utile au plan de tickets.
- [ ] Compte exact de l'ami développeur invité (ou blocage clairement signalé si identité inconnue); aucun compte deviné.
- [ ] Permissions appropriées, aucun secret enregistré.
- [ ] Fichiers éventuels du ticket soumis dans une PR unique; configuration externe vérifiée et notée.

**Validation locale.** `git status --short --branch`, vérifier que seuls les templates sont dans la PR. Sur GitHub, contrôler les réglages de `main`, afficher le formulaire de nouvelle issue et le PR template (brouillon possible), confirmer le Project et l'invitation.

**Branche + commit + merge.** `feature/p0-t9-regles-equipe-github`; commit proposé `P0-T9: ajouter les modèles GitHub`. GitHub Desktop: publier, créer PR liée, confirmer checks/revue, squash-merge. Les réglages de protection, Project et invitation ne sont pas des fichiers à committer.

**Mise à jour Notion après merge.** Cocher `Règles d'équipe GitHub`; consigner l'état de protection, l'existence des templates/Project et que l'invitation est envoyée/acceptée (sans recopier de données personnelles inutiles).

**Prompt de démarrage**

> Fais uniquement P0-T9 « Règles d'équipe GitHub » dans `HashCtrlShift/Psycko`. Je suis solo/dev novice Git sous Windows, VS Code/GitHub Desktop, repo local `C:\Users\raphs\Psycko`; lis `CLAUDE.md` et `ARCHITECTURE.md`. Dépendance P0-T4. `main` était protégée à l'instantané précédent; vérifie les règles réelles sans jamais diminuer la protection ni faire de push direct. Mets en place PR obligatoire, template d'issue et de PR, tableau GitHub Projects et invitation du développeur. N'invente pas son handle: demande-le au propriétaire et n'invite personne avant confirmation; toute modification d'accès doit être confirmée. Propose les chemins `.github/ISSUE_TEMPLATE/bug_report.yml`, `task.yml`, `.github/PULL_REQUEST_TEMPLATE.md` et un tableau simple, en précisant que ces schémas/colonnes ne sont pas spécifiés par Notion. Aucun code jeu/tests NUnit. Guide-moi dans l'interface GitHub et GitHub Desktop; message proposé `P0-T9: ajouter les modèles GitHub`; PR unique et squash-merge pour les fichiers versionnés. Rappelle la mise à jour Notion après merge.

### P0-T10 — Cadre légal et aides

**Titre exact Notion:** `Cadre légal et aides`.

**Objectif.** Formaliser le cadre de collaboration avec les deux amis — rôles, revenus, cession des droits — faire le point sur le statut et prendre un premier contact avec la Région Nouvelle-Aquitaine et la CCI. Le critère Notion indique: contacts pris; accord écrit non bloquant pour le Palier 0.

**Prérequis.** Aucun. Ce ticket est un suivi organisationnel, non un avis juridique.

**Périmètre.** Préparer les points à aborder, obtenir un premier contact/information et faire consigner les décisions/points en suspens par le propriétaire. L'accord écrit est à obtenir selon disponibilité mais son absence ne bloque pas l'achèvement du Palier 0, conformément à Notion.

**Hors périmètre.** Fournir un avis légal ou fiscal, choisir une forme juridique au nom du propriétaire, signer à la place des personnes, publier nom/adresse/revenus/conditions privées dans GitHub, faire une demande de financement formelle non décidée, faire passer l'accord comme une exigence bloquante pour tous les tickets.

**Fichiers à créer/modifier.** Aucun fichier projet prescrit par le ticket; contacts et accords sont hors dépôt. **Proposé uniquement si le propriétaire le souhaite:** note non sensible `docs/equipe-cadre.md` contenant les rôles et actions sans données personnelles/financières confidentielles. Ne pas créer/committer cette note sans accord du propriétaire. Contrat privé à conserver hors repo et hors conversation IA.

**Étapes pas à pas.**
1. Préparer une liste de questions neutre: rôles des deux amis, contribution attendue, droits sur code/créations, rémunération/revenus, statut actuel, moment d'une évolution juridique, aides possibles pour le prototype.
2. Contacter la Région Nouvelle-Aquitaine et la CCI par leurs canaux officiels; enregistrer seulement la date/contact et les prochaines étapes dans un espace privé du propriétaire. Pas besoin de transmettre d'informations personnelles à l'IA.
3. Organiser un point avec les amis; distinguer « accord de principe » et document signé; faire vérifier les modalités par avocat/experte-comptable ou conseiller compétent avant signature/transfert de droits/versement.
4. Conserver les documents signés dans un espace privé avec accès restreint, pas dans le dépôt public GitHub. Éviter secrets ou scans d'identité.
5. Si aucune modification de dépôt n'est requise, le ticket peut être clôturé dans GitHub/Notion suivant le flux convenu; une PR vide n'a pas de sens. La règle générale Notion du merge par ticket concerne le travail versionné; demander au propriétaire comment tracer un ticket administratif. Cette adaptation est **proposée**, car le ticket n'indique aucun fichier livrable.
6. Si une note publique non sensible est explicitement demandée, la garder dans un changement distinct de périmètre minimal; branche et PR selon le workflow standard, sans inclure accord privé.

**Tests NUnit attendus.** Sans objet.

**Critères d'acceptation**
- [ ] Premier contact avec Région Nouvelle-Aquitaine effectué.
- [ ] Premier contact avec CCI effectué.
- [ ] Point fait sur le statut ou étape de conseil planifiée et documentée privément.
- [ ] Rôles/revenus/droits entre amis discutés; accord écrit recherché/état indiqué, sans faire de son absence un blocage du Palier 0.
- [ ] Aucun document confidentiel/personal data n'est committé ou communiqué à l'IA.

**Validation locale.** Aucune commande de build/test. Validation par preuve humaine privée: contacts effectués et compte rendu minimal dans les notes personnelles du propriétaire. Ne pas joindre les échanges ou contrats au dépôt.

**Branche + commit + merge.** Pas de fichier de projet prescrit; branche/commit/PR ne sont nécessaires que si le propriétaire choisit un artefact non sensible à versionner. Si oui, proposition de branche `feature/p0-t10-cadre-legal-aides` et commit `P0-T10: documenter le cadre d'équipe`; ne jamais committer les documents privés. Si aucun artefact n'est fusionnable, demander une règle de clôture administrative avant de marquer le ticket comme fait, au lieu de fabriquer une PR vide.

**Mise à jour Notion après merge/achèvement.** Reporter l'état des contacts et de la discussion, sans données personnelles sensibles. Notion précise que l'accord écrit ne bloque pas le Palier 0; ne pas le changer en critère bloquant sans décision du propriétaire.

**Prompt de démarrage**

> Traite uniquement P0-T10 « Cadre légal et aides ». Contexte Psycko, développeur solo en France. Le ticket Notion demande un accord écrit avec les deux amis (rôle, revenus, cession des droits), un point sur le statut et un premier contact avec la Région Nouvelle-Aquitaine et la CCI; il précise que l'accord écrit ne bloque pas le Palier 0. Je joins CLAUDE.md/ARCHITECTURE.md mais ce travail est administratif: ne donne pas d'avis juridique/fiscal, ne signe rien, ne contacte personne sans ma demande et ne demande pas de secrets. Prépare une checklist de questions et aide-moi à organiser les prises de contact, en recommandant de faire examiner tout accord par un professionnel compétent. Garde les documents privés hors dépôt et hors chat. Aucun fichier est spécifié: ne crée pas de PR vide; si une note non sensible est utile, demande mon accord et marque le chemin/contenu comme proposition. Donne-moi la checklist d'acceptation et rappelle de noter l'état dans Notion, sans divulguer de données confidentielles.

### P0-T11 — Deux applications : cadre

**Titre exact Notion:** `Deux applications : cadre`.

**Objectif.** Sur le même projet Unity, établir deux profils de build et identifiants d'application: l'application des joueurs (Officiel seulement) et celle des développeurs (choix « Développement » ou « Officiel » au démarrage). Utiliser `PSYCKO_DEV`; le choix d'environnement et l'interface de tests ne doivent pas exister dans l'application des joueurs.

**Prérequis.** P0-T5; réglages Unity/Git opérationnels. Confirmer le fonctionnement de Build Profiles dans la version exacte Unity 6000.3.19f1 et l'état des scripts de définition existants.

**Périmètre.** Marqueur compile-time `PSYCKO_DEV`, deux profils de build indépendants du même projet avec application IDs séparés, exclusion de l'UI/du choix dev du build joueur. Aucune connexion réelle au backend n'est demandée dans ce ticket. L'application de développement offre le choix des environnements, sans configurer de credentials de production dans le dépôt.

**Hors périmètre.** Implémenter le backend, PlayFab/Photon, systèmes de compte, Boutique, succès, écran de test complet, distribution des secrets, publication sur store, intégrer toutes les fonctions futures réservées à l'interface de tests.

**Fichiers à créer/modifier** (dépendent du format Unity installé; ces chemins sont **proposés** et doivent être confirmés dans le projet avant création):
- `ProjectSettings/ProjectSettings.asset` (Define Symbols et application identifier par cible, si Unity le stocke ici)
- `Assets/Settings/Build Profiles/Players.asset` et `Assets/Settings/Build Profiles/Developers.asset` ou format correspondant de Build Profiles Unity (ne pas inventer un format de profil)
- `Assets/Scripts/Presentation/BuildEnvironment/BuildEnvironmentSelector.cs` (**proposé**, code limité à la sélection/config locale dev)
- `Assets/Scripts/Presentation/BuildEnvironment/BuildEnvironmentSelector.cs.meta` (généré par Unity et versionné)
- Le cas échéant, `ProjectSettings/EditorBuildSettings.asset` et `.meta` pertinents, seulement après inspection.

**Étapes pas à pas.**
1. Mettre `main` à jour dans GitHub Desktop; créer `feature/p0-t11-deux-applications` après vérification P0-T5. Ouvrir le projet avec Unity 6000.3.19f1.
2. Inspecter les Build Profiles, `ProjectSettings/ProjectSettings.asset`, symboles existants et paramètres Android/PC; noter l'état initial. Identifier sans fuite les deux application IDs requis. Ils ne sont pas fournis: demander au propriétaire, ne jamais inventer un ID de production.
3. Ajouter `PSYCKO_DEV` uniquement au profil/définition développeur (ou conditionner le code avec le mécanisme Unity exact vérifié). Vérifier que le build joueur compile sans menu de sélection ni fenêtre de tests.
4. Créer les deux profils du même projet; assigner l'ID Officiel à Players et l'ID dev à Developers. Valeurs d'identifiants laissées en paramètres ou placeholders localement jusqu'à réception des identifiants; pas de secrets dans Git.
5. Implémenter un sélecteur minimal au démarrage uniquement sous `#if PSYCKO_DEV` permettant Développement/Officiel. Dans le build joueur, garantir la voie Officiel seule. Les endpoints et secrets de déploiement ne sont pas inclus.
6. Construire les deux applications pour une cible disponible; vérifier qu'elles s'installent côte à côte (Notion critère) et que le profil détermine le bon ID. Si l'environnement n'offre pas de téléphone/plateforme, consigner le test restant et ne pas déclarer « installé » sans preuve.
7. Tester le contenu compilé: la sélecteur et future interface de tests ne doivent pas apparaître dans le build joueur. Refaire build développement et vérifier les deux options au démarrage.
8. Contrôler que les fichiers de profil/meta Unity sont tous suivis et qu'aucun secret n'est inclus. Dans GitHub Desktop, revue des changements; commit proposé `P0-T11: séparer les profils d'application`; PR et squash-merge.

**Tests NUnit attendus.** Pas de test de règles. Test de compilation conditionnelle/build par configuration et test manuel d'installation/identifiant. Si tests EditMode techniques sont créés, ils doivent rester dans le périmètre du flag et ne pas introduire NUnit métier.

**Critères d'acceptation**
- [ ] Deux profils du même projet identifiés sans ambiguïté; application IDs distincts et fournis par le propriétaire.
- [ ] Build des joueurs: Officiel uniquement, aucun choix d'environnement ni interface de test.
- [ ] Build développeurs: symbole `PSYCKO_DEV` et choix Développement/Officiel au lancement.
- [ ] Si matériel/distribution disponible, les deux installs coexistent; sinon le test matériel restant est explicitement documenté, pas faussement accepté.
- [ ] Aucun secret/identifiant privé inventé ou publié; `.meta` requis versionnés.
- [ ] PR unique, builds contrôlés, CI/revue et squash merge.

**Validation locale.** Dans Build Profiles Unity, produire build avec profil joueurs puis développeurs; vérifier manifeste/identifiant de chaque paquet par l'outil approprié au format (pour Android, confirmer l'application ID dans les paramètres/build); lancer et inspecter l'écran initial. Si aucune cible mobile n'est disponible, vérifier la configuration et inscrire l'installation comme test bloqué, non réussi. Dans le terminal: `git status --short --branch`.

**Branche + commit + merge.** `feature/p0-t11-deux-applications`; commit proposé `P0-T11: séparer les profils d'application`. GitHub Desktop: publish → PR liée → vérifier builds/CI/revue → squash merge.

**Mise à jour Notion après merge.** Cocher P0-T11 seulement après critères; noter profils, symbole et vérifications d'installation. Ne pas enregistrer IDs sensibles ou secrets dans le commentaire.

**Prompt de démarrage**

> Travaille uniquement sur P0-T11 « Deux applications : cadre » du projet Psycko. Contexte: solo dev débutant Git sur Windows `C:\Users\raphs\Psycko`, Unity 6000.3.19f1, VS Code et GitHub Desktop. Lis les deux fichiers joints, vérifie P0-T5, puis inspecte la version et les réglages Unity existants avant toute édition. Il faut deux profils du même projet: application joueurs (Officiel seulement) et développeurs (choix Développement/Officiel au démarrage), avec symbole `PSYCKO_DEV`; le choix d'environnement et interface tests absents du build joueur. Aucun service backend n'est demandé. Ne crée pas d'identifiants: demande les deux application IDs au propriétaire, et ne commite aucun secret. Les chemins de Build Profiles et le script `BuildEnvironmentSelector.cs` sont proposés, pas prescrits; utilise le format réellement généré par Unity. Guide-moi pour construire et distinguer les deux profils, tester exclusion du sélecteur dans Players et installation côte à côte (si matériel disponible), créer la branche `feature/p0-t11-deux-applications`, PR et squash merge. Message proposé: `P0-T11: séparer les profils d'application`, non convention verrouillée. Rappelle la mise à jour Notion seulement après merge et preuves.

### P0-T12 — Format du journal de partie

**Titre exact Notion:** `Format du journal de partie`.

**Objectif.** À partir de l'analyse des journaux anciens (Arbo 9) et de la proposition Arbo 9.1, fixer un schéma pour l'en-tête et une ligne d'événement: JSON canonique conservé, fiche de recherche, deux exports CSV et durée de conservation; validation par Ekinox.

**Prérequis.** P0-T1. Consulter la page Arborescence actuelle, spécifiquement sections 9 et 9.1, et les sources présentes d'analyse de logs (`GameLogs_...xlsx` / notes si accessibles au propriétaire). Ne pas concevoir une implémentation Core; journal concret arrive à P1-T53.

**Périmètre.** Documenter le contrat de format et les points validés avec Ekinox, en distinguant: format des données, exports, champs de fiche et rétention (décisions distinctes). Le JSON reste la source; CSV dérivés, un résumé une ligne par partie et un détail une ligne par événement, d'après `ARCHITECTURE.md`. Masquer/protéger les cartes privées dans les vues publiques et utiliser des identifiants, non du texte d'interface.

**Hors périmètre.** Coder writer/reader/replayer, stockage serveur, implémenter rétention effective ou RGPD, exporter des données réelles, inclure des pseudos/IDs utilisateurs réels dans l'exemple, figer une durée si pas explicitement validée, supprimer les logs anciens.

**Fichiers à créer/modifier** (**proposé**, car le ticket ne prescrit aucun chemin):
- `docs/game-log-format.md` (contrat de format décisionnel distinct du code)
- `docs/examples/game-log-example.json` (**proposé**, exemple entièrement fictif et non sensible; à n'ajouter que si utile)
- `ARCHITECTURE.md` et/ou la page Arborescence Notion ne sont modifiés que si Ekinox approuve le changement; suivre la procédure habituelle de mise à jour après merge et ne pas modifier Notion sans demande.

**Étapes pas à pas.**
1. Lire la section 9 de `ARCHITECTURE.md` et la page Arborescence de Notion fournie par un URL/ID exact si elle doit être consultée. Comparer l'analyse de logs anciens si le propriétaire la met à disposition; ne pas extrapoler depuis un nom de fichier.
2. Ouvrir une fiche de décision avec en-tête, événement et listes des deux exports. Le contenu d'`ARCHITECTURE.md` décrit déjà: version de règles, config, graine, actions, échanges, dons, actions bots, numéro de tour, zone d'origine, causes de ramassage et pioches; résumé CSV avec une ligne par partie; détail CSV avec une ligne par événement; JSON identifié et événements ordonnés. Utiliser cela comme base, pas comme autorisation de changer le GDD.
3. Définir explicitement les identifiants/champs, formats/types, ordre/versionnement, champs nullable, représentation des cartes, temps injecté (pas d'horloge dans Core) et règles de confidentialité. Marquer **proposé** tout détail absent des documents.
4. Présenter à Ekinox pour validation de format, colonnes des CSV, fiche de recherche et durée. Le document architecture indique actuellement 30 jours pour logs ordinaires et un an pour signalés/anormaux mais dit aussi durée à confirmer après mesure console P2-T11; la liste Notion demande de « fixer » la durée à ce ticket. Ne pas trancher seul: recueillir explicitement la décision et documenter la contradiction temporelle.
5. Distinguer journal conservé (JSON) de la fiche résumée (durée indiquée sans limite dans l'architecture) et exports CSV générés. Confirmer que cartes cachées et mains privées n'apparaissent pas en événements/public views; en données privées, minimiser et définir accès. Toute affirmation légale/retention RGPD doit être validée par le propriétaire/conseil.
6. Décrire schéma et deux CSV dans `docs/game-log-format.md` (chemin proposé); inclure mini-exemples synthétiques seulement si Ekinox valide et n'utiliser aucune donnée du joueur. Si le format final doit vivre seulement dans `ARCHITECTURE.md`, obtenir accord avant d'éditer ce document.
7. GitHub Desktop: créer `feature/p0-t12-format-journal`; dans VS Code, revérifier diff; build non applicable. Commit proposé `P0-T12: documenter le format des journaux`; PR liée au ticket, revue/CI, squash merge.
8. Après merge, reporter la décision et lier le document; ajouter une action future pour toute partie dont mesure ne peut être faite avant P2-T11. La CI ne valide pas la décision métier.

**Tests NUnit attendus.** Aucun. Vérification documentaire: JSON d'exemple syntaxiquement valide si exemple retenu (`ConvertFrom-Json` en PowerShell ou outil équivalent), colonnes conforme à l'accord explicite. Ne pas écrire des tests `GameLogWriter` qui n'existent pas encore.

**Critères d'acceptation**
- [ ] En-tête JSON et forme/version d'une ligne d'événement définis sur base Arbo 9/9.1.
- [ ] JSON canonique conservé, fiche de recherche décrite, exports résumé et détail explicités.
- [ ] Privacy: pas de texte UI, identifiants stables, séparation publique/privée et non-divulgation de cartes cachées/mains adverses cohérentes avec CLAUDE/ARCHITECTURE.
- [ ] Durée de conservation écrite seulement après arbitrage propriétaire; conflit « fixer maintenant » vs mesure P2-T11 signalé et décision consignable.
- [ ] Format validé par Ekinox conformément au critère exact du ticket.
- [ ] Aucune donnée personnelle, ancien journal réel ou implémentation Core introduite.
- [ ] PR unique/documentation relue/merge squash (si un fichier est livré).

**Validation locale.** Relecture manuelle contre `ARCHITECTURE.md` sections 4, 9 et 9.1; vérifier cohérence du versionnement, des champs et deux CSV. Si JSON exemple ajouté, le parser local sans erreur. Pas de build NUnit/Core à ce stade.

**Branche + commit + merge.** `feature/p0-t12-format-journal`; commit proposé `P0-T12: documenter le format des journaux`. GitHub Desktop: publier branche, lier PR à P0-T12, obtenir validation d'Ekinox/CI si configurée, squash merge.

**Mise à jour Notion après merge.** Cocher P0-T12 après validation explicite; reporter lien au contrat/decision, confirmer durée et préciser si réexamen après mesures P2-T11. Ne pas modifier Notion avec une valeur déduite.

**Prompt de démarrage**

> Je travaille uniquement sur P0-T12 « Format du journal de partie » de Psycko. Lis `CLAUDE.md` et `ARCHITECTURE.md` joints, inspecte d'abord les sections Logs 9/9.1 et les éventuels documents de mesure effectivement présents. Je suis solo dev sous Windows `C:\Users\raphs\Psycko`, novice Git, VS Code/GitHub Desktop, Unity 6000.3.19f1. Le ticket dépend de P0-T1. Il faut définir avec validation d'Ekinox l'en-tête et l'événement JSON, JSON canonique, fiche de recherche, deux CSV et rétention. L'architecture décrit déjà les champs/exports, identifiants et confidentialité; respecte-les. Incohérence à résoudre explicitement: le ticket dit fixer la rétention ici, mais ARCHITECTURE indique 30 jours / un an signalé et qu'elle reste à confirmer après mesure P2-T11. Ne tranche pas seul et n'affirme pas une conformité RGPD. Propose `docs/game-log-format.md` comme chemin, marqué proposition; pas de code writer/reader/replayer, pas de tests NUnit ni données réelles/personnelles. Présente les décisions à obtenir et guide-moi dans la rédaction/validation du format, sans inventer de décision. Si un livrable documentaire est approuvé, utilise la branche `feature/p0-t12-format-journal`, propose le commit `P0-T12: documenter le format des journaux` (format proposé, non verrouillé), puis explique la PR et le squash-merge dans GitHub Desktop. Après merge, rappelle-moi de mettre Notion à jour. Ne prétends pas avoir obtenu l'accord d'Ekinox ni modifié Notion.

## E. Sortie du Palier 0, points ouverts et incohérences

### Critères de sortie Palier 0 (référence Notion/CLAUDE)

- [ ] Dépôt propre, sans code ancien non voulu sur `main`; `v0-legacy` conservé comme archive intacte et non fusionnée.
- [ ] Structure attendue en place: `Assets/Scripts/Core/`, `Bots/`, `Presentation/`, `Progression/` (vide), `Tests/`, ainsi que `Tools/PsyckoConsole/`; aucun dossier/assembly réseau ou serveur dédié avant Palier 5.
- [ ] Six assemblies des couches/tests définies avec frontières vérifiées; Core sans Unity.
- [ ] Projet Core/Bots partagé avec dotnet et squelette console; `dotnet build` réussit sur projet vide.
- [ ] CI déclenchée et verte sur PR; exécute le build et le squelette console. NUnit et couverture s'ajoutent seulement au Palier 3.
- [ ] `CLAUDE.md` et `ARCHITECTURE.md` reflètent les règles/structure de référence; mêmes versions dans le dépôt et les prompts d'IA.
- [ ] Réglages Git Unity vérifiés sur un clone neuf, règles GitHub (main protégée/PR), deux applications préparées selon P0-T11, format du journal validé selon P0-T12.
- [ ] Les décisions de statut et d'aide/contact P0-T10 sont suivies, sans que l'accord écrit soit artificiellement déclaré blocage du Palier 0.
- [ ] Tous les tickets restant à faire sont livrés par ticket, avec PR de portée unique, CI/revue, merge squash, puis Notion actualisé juste après chaque merge.

### Questions / incohérences à résoudre sans invention

1. **P0-T1 / page racine Notion:** T1 est coché et dit que les questions restantes sont non déterminantes, mais la section « Questions bloquantes » de la racine garde au moins le point 0.1 non coché sur la déconnexion pendant l'échange pré-partie. La remarque verte « joueur noté Absent » ne paraît pas répercutée dans l'état checkbox. À réconcilier par le propriétaire avant d'affirmer que la liste bloquante est vide.
2. **P0-T4 / dépôt:** le ticket est coché mais les chemins GitHub observés sur `main` contiennent encore `Assets/_Recovery.meta`, `PsyckoCloneTest.slnx` et ne montrent pas l'arborescence Core/Bots/Presentation/Progression/Tests ni `Tools/PsyckoConsole/`. La branche `p0-nettoyage-restes` existe et la branche main paraît être issue d'une structure plus récente, mais les preuves observées ne permettent ni d'inférer que les deux fichiers sont « anciens code » ni de les effacer. Examiner historique/PR et réconcilier le statut plutôt que supprimer.
3. **P0-T5 / P0-T9:** la branche `feature/p0-t5-reglages-unity-git` est listée, mais branches actuelles et statut protégé ne révèlent pas le contenu d'une PR/merge. La présence de `.editorconfig`, `.gitignore`, `.gitattributes` n'établit pas Visible Meta Files, Force Text, LFS, UnityYAMLMerge ou clone neuf. Vérifier commits/PR et paramètres réels; garder la protection main observée.
4. **P0-T6–T8:** les dossiers/projets dotnet et CI ne ressortent pas dans l'arbre `main`; les tickets sont non cochés et dépendent de décisions à prendre. Les chemins `.asmdef`, TFM/SDK et workflow sont proposés et devront être adaptés aux vrais fichiers Unity.
5. **P0-T10:** les démarches et accord sont de nature privée/humaine. Le ticket ne prescrit pas de fichiers, mais la règle d'équipe donne le modèle ticket=PR=merge. Le propriétaire doit décider comment clôturer un ticket administratif sans livrable fusionnable. Aucun avis ou accord ne peut être prétendu par l'IA.
6. **P0-T11:** les deux application IDs ne sont pas présents dans les sources consultées; ne pas les inventer. Les chemins et format des Build Profiles dépendent de Unity 6000.3.19f1; vérifier avant création.
7. **P0-T12:** conflit de décision: le ticket demande de fixer la durée de conservation; l'architecture donne 30 jours / un an (signalé ou anormal) provisoires et la renvoie à la mesure console P2-T11. `CLAUDE.md` indique lui-même que les durées restent à confirmer après mesure. Obtenir une décision explicite et distinguer durée du JSON des fiches conservées sans limite.
8. **Règles Git:** les exemples de nom de branche ne sont pas identiques partout: `CLAUDE.md` et « Tickets des Paliers » prescrivent `feature/p1-t12-nom-court`, tandis que Configuration technique 9.4 donne `P1-T03-comparaison-hauteurs`. Comme `CLAUDE.md` l'emporte sur Notion, ce plan applique `feature/p0-tN-nom-court`. PR liée, revue et squash sont concordants. Aucune convention de message de commit n'est écrite; les messages `P0-Tn: ...` restent proposés.
9. **État réel vs snapshot:** le GitHub connecté rapporte un arbre de main et les branches/tags au moment de sa réponse; avant chaque futur ticket, actualiser et re-vérifier. Les fichiers transmis en uploads peuvent être des copies et ne remplacent pas le code actuellement livré.

### Inventaire des éléments « (proposé) » de ce plan

- Format de message de commit `P0-Tn: verbe bref`, car aucune convention de commit n'est écrite dans les sources.
- Chemins `.asmdef` et réglages précis de références des assemblies de test; structure précise du projet .NET, TFM/SDK compatibles, éventuel `README.md` et `Directory.Build.props`.
- Détails opérationnels CI: `.github/workflows/ci.yml`, permissions minimales, versions d'actions pinées et option d'exécution console neutre; aucun workflow ne doit simuler du gameplay.
- Schéma précis des templates GitHub, colonnes du Project v2 et arrangement de protection si la configuration existante ne suffit pas.
- Note documentaire P0-T10 éventuelle; aucune n'est exigée par le ticket.
- Chemins/noms des Build Profiles Unity et script `BuildEnvironmentSelector.cs`; application IDs restent à obtenir, jamais des valeurs générées par l'IA.
- `docs/game-log-format.md`, exemple JSON fictif et tous les champs/types non explicitement spécifiés; rétention à confirmer.
- Ordre d'exécution proposé pour les tickets indépendants; l'ordre des IDs ne vaut pas ordre d'exécution.

