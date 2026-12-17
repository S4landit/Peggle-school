Concept – Roguelike Peggle, gebaseerd op Balatro

Roguelike Peggle clone

Beschrijving

    Bal: Gewoon een bal
    Targets of bumps: gewoon pegs
    Score: Je krijgt elke peg die je raakt 4 chips. Dan krijg je elke 4 pegs die je raakt 1 mult, daarna wordt de 4 vermenigvuldigd door 1.5 om het moeilijker te maken
    Doel: Je moet meer punten halen dan benodigd. In de eerste ronde is dat 300, dan in de 2e 450, in de 3e 600, in de 4e 800 en zovoort. Zo zorg ik dat de speler met mijn gamemechanics moet werken, want anders kan je niet genoeg punten halen.

Stijl en sfeer

Structuur van het level

    Bovenaan: kanon, en 2 balken die kunnen helpen met richten of stuiteren.
    Midden: veld met targets.
    Onderaan: opvang of doelgebied voor het einde van de beurt.

Levelschets

   <img width="667" height="492" alt="grafik" src="https://github.com/user-attachments/assets/eeb55669-ec30-4989-9136-a4ae0b589cd4" />


Reflectie – Week 1

    Ik heb deze week een concept gemaakt en een simpel peggle spel. Er is nog geen kanon, maar een vallende bal en een peg om tegenaan te botsen, die ik zou kunnen klonen om hem werkende te maken.
    Ik heb een aantal fouten gemaakt en van geleerd, zoals dat mijn Peg geen trigger moest zijn :P

Reflectie – Week 2

    Ik heb mijn Pegs laten inspawnen, wat een paar keer misging. Mijn while-loop werkte niet helemaal en mijn Unity liep volledig vast, dat was leuk.
    Uiteindelijk heb ik tijdelijk een array gemaakt met een gemakkelijk Python-script en die in c# gezet. 
    Het kanon werkt en draait mee met de muis, maar schiet nog geen ballen, en laat ze inplaats daarvan vallen

Reflectie – Week 3

    Ik heb een UI en een manager gemaakt. De manager past de UI aan met functies die vanuit andere scripts, voornamelijk de bal, worden aangeroepen. Ik heb sound effects toegevoegt voor als de bal een peg raakt,
    ik heb het kanon laten schieten en ik heb balken toegevoegd die zorgen dat je je bal niet teveel naar links of rechts kan schieten.
    Ik heb de UI voor nu van Balatro 1:1 overgenomen, uit gebrek aan een eigen art direction.

Reflectie – Week 4

    Het kanon laad nu op gebaseerd op hoelang je de spatiebalk indrukt, ik heb hier voor nu nog geen zichtbare indicator voor. De pegs gaan kapot als je ze 3 keer raakt en knipperen blauw - oranje - rood als een indicator. 
    Er is een mini-"animatie" die laat zien hoeveel je precies hebt gescoord met deze bal, en verder heb ik bestaande scripts, zoals de peggle-spawner, die nu een while-loop gebruikt in plaats van een hardcoded array met 69 items.

Reflectie - Week 5

    Ik heb ook gekleurde pegs toegevoegd voor een beter combo-systeem, omdat het huidige enigzins onlogisch en oneerlijk is.
    Het kanon gebruikt nu addforce in plaats van een timer. De main gameplay loop is zo goed als af, en ik ben begonnen met de shop

<img width="1661" height="1000" alt="Schermafbeelding 2026-12-17 125713" src="https://github.com/user-attachments/assets/ee615200-e753-4505-9678-e12b2450300d" />

