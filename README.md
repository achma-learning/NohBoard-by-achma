i have another idea, how about analyse this repo using claude-code and then creating a userscript that add a visual keyboard to 10f website and all internet website, 
 make two userscript variant, 
 variant 1 : work only on 10f fingers and similar website, but mainly 10f fingers , and it add a new button https://10fastfingers.com/typing-test/english#panel4 , that dispaly a keyboard and add a checkbox to make it dragable , and ability to custominze keyboard layout and color inside the panel

 variant 2 : userscript add a resizable keyboard on every page with hub like style that display current typing speed inpsired from this userscript : "github.com/wRadion/10FFLiveWPMScript"

 ---
Analyse de la Licence GNU GPL v2
Bonjour Mohamed-Aymane ! Cette licence est la GNU General Public License version 2 (GPL v2), une licence open source "copyleft" créée par la Free Software Foundation (FSF) en 1991. Elle garantit les quatre libertés fondamentales du logiciel libre : exécuter, étudier, redistribuer et modifier le code. Contrairement aux licences permissives (comme MIT), la GPL impose que toute œuvre dérivée reste sous GPL (obligation de partage du code source).

Permissions clés pour ton cas (fork GitHub + modifications)
Section 2 : Tu peux librement modifier le code (créer un "work based on the Program"). C'est parfait pour ton fork !

Conditions obligatoires lors de la redistribution (GitHub, etc.) :

Obligation	Détails
Notices de modification (2a)	Ajoute des commentaires visibles dans les fichiers modifiés : "Modifié par [Ton nom] le [date]".
Licence entière (2b)	Ton fork doit rester sous GPL v2 (ou version ultérieure si autorisé). Fournis le code source complet à quiconque reçoit ton code.
Avertissement interactif (2c)	Si le programme est interactif, affiche un message avec copyright, absence de garantie et lien vers la GPL.
Source code (Section 3)	Distribue le code source avec les binaires, ou offre-le gratuitement (ex. via GitHub).
Fork GitHub : Totalement autorisé (Section 1). Ton repo fork hérite automatiquement de la GPL.

Ce que tu NE peux PAS faire
Changer la licence (ex. passer à MIT ou propriétaire) : Toute distribution doit rester GPL (Section 4).

Ajouter des restrictions (Section 6).

Distribuer sans source code (sauf exceptions précises).

Comment appliquer à ton nouveau programme (section "How to Apply")
Ajoute ceci en haut de chaque fichier source modifié :

text
NomDuProgramme version X, Copyright (C) 2026 Mohamed-Aymane ACHEGHNED

Ce programme est un logiciel libre ; vous pouvez le redistribuer ou le modifier suivant les termes de la GNU General Public License telle que publiée par la Free Software Foundation ; soit la version 2 de la License, ou (à votre option) toute version ultérieure.

Ce programme est distribué dans l'espoir qu'il sera utile, mais SANS AUCUNE GARANTIE, sans même la garantie marchande ou d'adéquation à un usage particulier. Consultez la GNU General Public License pour plus de détails.

Vous devez avoir reçu une copie de la GNU General Public License avec ce programme ; si ce n'est pas le cas, écrivez à la Free Software Foundation, Inc., 51 Franklin Street, Fifth Floor, Boston, MA 02110-1301, USA.
Exemple pour un programme interactif (au démarrage) :

text
MonProgramme v1.0, Copyright (C) 2026 Mohamed-Aymane ACHEGHNED
Ce logiciel est fourni SANS GARANTIE ; tapez 'warranty' pour détails. Logiciel libre sous GPL ; tapez 'license' pour conditions.
Résumé pour tes modifications
Étape	Action
1. Modifier	Librement dans ton fork.
2. Commit	Ajoute notices de changement + copyright personnel.
3. Push GitHub	Le repo reste GPL v2 ; source publique.
4. Distribuer	Fournis GPL complète + source.
Tu es 100% autorisé à modifier et redistribuer via GitHub, tant que tu respectes ces règles. C'est conçu pour ça ! Sources officielles : GNU.org GPL v2.

As-tu des détails sur le projet (langage, type de mods) pour que je t'aide à générer les notices exactes ?
 ---


# NohBoard

NohBoard is a keyboard visualization program. I know certain applications already exist that do just this, display your keyboard on-screen. And even more probably. However, so far I have found none that were both free and easy to use. That's where this program came in, I made it to be free and easy to use, without any fancy graphics, and easily capturable (possibly with chroma key). Furthermore, it's very customizable.

## Rewrite

An initial version was made in C++, this originated from the desire to make something with graphics, and what I knew was [OBS](http://github.com/jp9000/OBS), now replaced by [OBS Studio](http://github.com/jp9000/obs-studio). That's why I started in the same spirit, using C++, and rendering with DirectX. However, having spent most of my time on C# during at least the last decade or so, I decided that I would be much more able to create awesome things in this language. That's when I re-started. Rather than using DirectX, I switched to GDI+, as we're Windows only (I'm sorry, but I just really don't use any other OS, and so far it is still the go-to OS for gaming). No really fancy graphics are required, no 3D is required. This also makes it easier to capture, as a simple window capture in OBS will do the trick now, rather than having to fiddle with game capture which might not work due to a game typically being run at the same time as NohBoard.

## Contributors

**Maintainer / original author**
- Eric "ThoNohT" Bataille (e.c.p.bataille@gmail.com) - Original author

**Contributors**
- Marius "Buttercak3" Becker - Various bugfixes
- Ivan "YaLTeR" Molodetskikh - Added the scroll counter *(NohBoard classic)*
- Michal Mitter - Added button outline *(NohBoard classic)*

**Keyboard layouts**
- BaronBargy
- Burning Fish
- Cloudwolf
- Daigtas
- Floatingthru
- HAJohnny
- Helixia
- joao7yt
- kernel1337
- Krazy
- layarion
- MCCrafterTV
- MtB1980
- TicTacFoe
- ToxicMirror
- WayZHC
- wingsltd
- zolia
- SirDifferential
- flyingmongoose
- JapanYoshi
- dchitra

If you want to contribute, either with code, with keyboard definitions or keyboard styles, feel free to fork this repository and provide your changes via a pull request, or other means of submitting your changes back to me.

## Changelog

For the changelog, see the [Releases](https://github.com/ThoNohT/NohBoard/releases) page.

## Full Documentation

See the [Wiki](https://github.com/ThoNohT/NohBoard/wiki) for full documentation.

## Donations

Donations are neither required nor requested. They are, however, always appreciated, and due to some demand, there now is the possibility to [donate](https://www.paypal.com/cgi-bin/webscr?cmd=_s-xclick&hosted_button_id=FFB9XFRWE5EK2).
Note that donations are to be made purely for appreciation of performed work, and not as a means of prioritizing or requesting future work. They will not in any way impact the speed or order in which features are implemented.

## License

NohBoard is licensed under the GPL version 2. The license agreement is attached in this repository and can be found [here](https://github.com/ThoNohT/NohBoard/blob/master/LICENSE).
