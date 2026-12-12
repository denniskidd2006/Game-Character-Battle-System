**SYSTEM PURPOSE**

a console based turn based game where a player selects one of their three characters to battle an enemy in a duel.
the player has 3 characters. the player has one character of each type. 
the types of characters are the following:
knight - has high health at the expense of lower base damage with the ability to shield bash
archer - has higher offensive abilities with the expensive of being more vulnerable, having lower base health. the archer also has a "power shot" ability
mage - has damage and health in-between that of the knight and archer. this character however can opt to heal himself for his turn. 

during a players turn they can choose to do the following:
attack, which deals damage to the enemy
defend, which reduces the damage they receive from their enemies next attack
initiate their special attack, which has different effects depending on the class

when a player has a turn, so does the enemy. the enemy is one of the 3 classes.
the enemy can attack or defend but can not use a special attack. 

if the players health is reduced to 0 or below, the player dies and they lose the round. this character can not be used until a fresh game has begun.
if the player reduces the enemies health to 0 or below, the player wins the round, score is added, and that character can be continued to be played in subsequent rounds.

after a game has been started, the only way you can start a new game with fresh characters is to select the "leave and start a new game" option when playing the game or have all characters die.
if you close the program in any other way, your previous characters and score will continue to the next game. 

this cycle repeats until all characters die.


**HOW TO OPEN AND RUN THE PROGRAM**

1) download the zip file.
2) unzip the file.
3) open visual studios
4) select "open a folder"
5) select the unzipped "Game-Character-Battle-SystemGame-Character-Battle-System" file
6) open solution explorer when loaded and find "gameCharacterBattleSystem.slnx" then double click this.
7) the program can now be ran. 

**DESIGN CHOICES**

Separated character types into unique classes all inheriting the "Character" parent class.
this allows me to assign special abilities to each class
in the case of the mage, it allows me to make use of a "max health" attribute that only the mage needs for his special ability to calculate the healing he will receive

the BattleData class has was created to allow me to write to text files seamlessly from both the main of program.cs and also in battle controller, updating the contents after each cycle of an individual battle 

the battle controller class is also of great importance. this acts as an example of encapsulation amongst the program as well as allowing me to separately create enemies that are local to that specific battle and store the relevant character only inside of an object.
using this, I can store all the data needed for an ongoing battle in one location, and make use of methods such as "playerTurn()" in a loop when appropriate to carry out an entire battle, while it also contains attributes used for conditions on these same said loops such as "win". 
