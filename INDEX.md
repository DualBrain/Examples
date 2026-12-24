# Index of examples

290 samples. Open a folder to read its README, which says how to run it.

Levels are numbered like courses: **101** beginner, **201** intermediate, **301** advanced, **401** is for the ones that make you ask why they are even in this list.

## 2600

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Catch the Ball](2600/Pong2) | 201 | Windows, Linux |  | A ball climbs the screen at a slant; slide your square along the top with the keypad to meet it, and it sounds and starts again from the bottom. |
| [Climbing Notes](2600/Notes) | 101 | Windows, Linux |  | A tune that climbs step by step, then jumps back, made with three lines of arithmetic on `Note`. |
| [Clock](2600/Clock) | 101 | Windows, Linux |  | Counts seconds and minutes and prints them in the OUTPUT region. |
| [Key Test](2600/KeyTest) | 101 | Windows, Linux |  | Shows which key is held and which was held last. |
| [Keypad Piano](2600/Key) | 101 | Windows, Linux |  | Play the eight notes from the keypad: keys 1 to 8. |
| [Note Walker](2600/NoteKey) | 101 | Windows, Linux |  | A scale that runs by itself and changes its step while you hold a key. |
| [One-Paddle Pong](2600/Pong1) | 201 | Windows, Linux |  | A ball bounces up and down while you move the paddle at the top with the keypad. |
| [Two-Part Tune](2600/Tune) | 101 | Windows, Linux |  | A rising scale with a second, alternating note after every step. |

## altair

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [23 Matches](altair/games/23Matches) | 101 | Windows, Linux |  | You and the computer take turns removing one, two or three matches from a pile of 23, and whoever is forced to take the last match loses. A coin flip decides who starts, and the computer plays a perfect strategy when it can. |
| [Amazing](altair/games/Amazing) | 301 | Windows, Linux |  | Asks for the width and length of a maze, then draws a random maze of that size in text, with one opening in the top row and one in the bottom row. |
| [Animal](altair/games/Animal) | 301 | Windows, Linux |  | Think of an animal and the computer tries to guess it by asking yes/no questions. When it is wrong it asks you for a new question that tells your animal apart from its guess, and it remembers the answer for the rest of the run. Type LIST to see the animals it knows. |
| [Bagels](altair/games/Bagels) | 201 | Windows, Linux |  | The computer picks a secret three-digit number with no repeated digits, and you try to guess it in up to 20 tries. After each guess it gives clues: PICO for a right digit in the wrong place, FERMI for a right digit in the right place, and BAGELS if no digit is right. |
| [Banner](altair/games/Banner) | 301 | Windows, Linux |  | Prints a message in giant block letters made of a character you choose, scaled to the width and height you ask for, and optionally centered on the page. Each letter is built from a seven-row bitmap stored in DATA statements. |
| [Basketball](altair/games/Basketball) | 301 | Windows, Linux |  | A text game of Dartmouth College basketball: you call the shots (long or short jump shot, lay up, set shot) and the defense, and the computer plays your chosen opponent through two halves with a score kept for each side. |
| [Blackjack](altair/games/Blackjack) | 301 | Windows, Linux |  | The card game 21 for one to seven players against a dealer. You place bets, then stand, hit, double down or split pairs; the program also handles insurance, dealer blackjack, a reshuffling deck and a running total of winnings for each player and the dealer. |
| [Bowling](altair/games/Bowling) | 201 | Windows, Linux |  | A game of ten-pin bowling for one to four players. You type ROLL to send each ball, the program draws the ten pins (O for down, + for standing), calls out gutter balls, strikes and spares, and prints a table of the balls rolled at the end. |
| [Bug](altair/games/Bug) | 201 | Windows, Linux |  | You and the computer take turns rolling a die to build an insect piece by piece: body, neck, head, two feelers, a tail and six legs. A part can only be added when the part it hangs from exists, and the first to finish a bug wins. After any change you can ask to see both bugs drawn in text. |
| [Calendar](altair/games/Calendar) | 201 | Windows, Linux |  | Prints a full-year calendar for 1979, one month at a time, with each month's header showing how many days of the year have passed and how many remain. The weekday columns run Sunday through Saturday. |
| [Checkers](altair/games/Checkers) | 301 | Windows, Linux |  | Plays checkers against the computer, which is X and moves first, with you as O. You enter moves as board coordinates, including multiple jumps, and the computer scores every legal move and picks the best one. |
| [Chief](altair/games/Chief) | 101 | Windows, Linux |  | A number trick. Chief Numbers Freek has you think of a number, do a string of arithmetic on it, and tell him the result; he then names your original number. If you doubt him he shows the arithmetic, and if you still do not believe him he draws a lightning bolt. |
| [Diamond](altair/games/Diamond) | 201 | Windows, Linux |  | Asks for an odd number between 5 and 21 and fills the page with a grid of small diamonds of that width, each drawn with rows that grow and then shrink. Each row is printed as the letters CC followed by exclamation marks. |
| [Flip Flop](altair/games/FlipFlop) | 201 | Windows, Linux |  | A puzzle where you must turn a row of ten X's into ten O's by typing a position from 1 to 10. Some positions flip only the chosen square, while others also flip a second, seemingly unpredictable square, so you have to work out the hidden rule. You can type 0 to reset the row or 11 to start a new puzzle. |
| [Hangman](altair/games/Hangman) | 201 | Windows, Linux |  | The classic word-guessing game. The computer picks a word from a built-in list, you guess letters one at a time, and each wrong guess adds a part to a gallows figure drawn on the screen. You lose after ten misses. |
| [Hexapawn](altair/games/Hexapawn) | 301 | Windows, Linux |  | A game of three pawns a side on a 3 by 3 board: you move first, and the computer starts out knowing only the rules and moving at random, but learns from each game it loses so it gets harder to beat. |
| [Hockey](altair/games/Hockey) | 301 | Windows, Linux |  | A simulated game of ice hockey between two teams that you name. You enter the players, the length of the game and then, for each possession, how many passes to make, what kind of shot to take and where to aim; the program narrates the play, the saves and the goals and prints a scoring summary. |
| [King](altair/games/King) | 301 | Windows, Linux |  | You are premier of Setats Detinu, a small island, for an eight-year term. Each year you decide how many square miles to sell to foreign industry, how many rallods to give to the people, how much land to plant and how much to spend on pollution control. You can be thrown out of office by famine, by hoarding money while people starve, or by letting foreign workers outnumber your own citizens. |
| [Letter](altair/games/Letter) | 101 | Windows, Linux |  | The computer thinks of a letter from A to Z and you guess it. After each guess you are told to try a higher or lower letter, and when you win the game tells you whether it took more than five guesses. |
| [Life](altair/games/Life) | 301 | Windows, Linux |  | Conway's Game of Life. You type in a starting pattern as lines of text, ending with DONE, and the program shows each generation on the screen with its generation number and population, advancing every time you press Return. |
| [Love](altair/games/Love) | 201 | Windows, Linux |  | Prints a large picture of the word LOVE in the style of artist Robert Indiana, built out of a message you type, up to 60 characters. The message repeats to fill the whole picture. |
| [Master Mind](altair/games/MasterMind) | 301 | Windows, Linux |  | The code-breaking game Mastermind with a twist: you choose the number of colors (up to 8), positions and rounds, then try to guess the computer's hidden code using black and white peg feedback, and afterward the computer tries to guess a code you think of. Scores for both sides are kept. |
| [Name](altair/games/Name) | 201 | Windows, Linux |  | Asks for your name, prints it backward, then prints the letters sorted into alphabetical order, and finishes with a pleasant sign-off. It teaches nothing about courtesy but a good deal about handling strings letter by letter. |
| [Poetry](altair/games/Poetry) | 201 | Windows, Linux |  | Writes random poetry in the style of Poe's The Raven, putting together stock phrases such as 'midnight dreary' and 'quoth the raven' with random commas, line breaks and indented lines. It pauses between verses until you press Return. |
| [Poker](altair/games/Poker) | 301 | Windows, Linux |  | A game of five-card draw poker against the computer, with $200 each. You see your hand, bet, choose up to three cards to replace, and the computer bets and draws too. If you run out of money you can sell your watch or diamond tie tack to the computer. |
| [Roulette](altair/games/Roulette) | 201 | Windows, Linux |  | A roulette table with 38 pockets (1 to 36, 0 and 00) and 50 bet types, including straight numbers, dozens, columns, odd, even, red and black. You place several bets per spin against the house, and your winnings and the house's bank are shown after each spin. |
| [Slalom](altair/games/Slalom) | 201 | Windows, Linux |  | A giant slalom ski race: you choose the number of gates (up to 25) and rate yourself as a skier, then at each gate you pick how much to speed up or slow down, trying to stay under the gate's top speed while keeping your time low enough to win a medal. |
| [Stars](altair/games/Stars) | 101 | Windows, Linux |  | A number guessing game with stars as clues. The computer picks a whole number from 1 to 100 and you have seven guesses; after each one it prints from one to seven stars, and the more stars, the closer you are. |
| [Tic Tac Toe 2](altair/games/TicTacToe2) | 201 | Windows, Linux |  | Tic-tac-toe against the computer on a numbered board (squares 1 to 9). You choose X or O and enter the square for each move; the computer replies, the board is shown after every move, and the game reports a win, a loss or a draw. |
| [Trap](altair/games/Trap) | 101 | Windows, Linux |  | A number-guessing game with a twist: you try to trap the computer's secret number between two numbers of your choosing, and it says whether the number is inside the trap, larger than both or smaller. You have six guesses to find a number from 1 to 100. |
| [Word](altair/games/Word) | 201 | Windows, Linux |  | A word-guessing game. The computer picks one of twelve five-letter words, and after each guess it tells you how many letters match and which letters they are, and shows the letters that are in exactly the right place. Type ? to give up and see the answer. |

## amiga

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Diamonds and Rings](amiga/Diamonds) | 101 | Windows, Linux |  | Filled diamonds, rings and a painted center on the Amiga's Workbench screen, in Microsoft's Amiga BASIC. |

## apple2e

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Lo-Res Rings](apple2e/LoResRings) | 101 | Apple IIe |  | Nested rectangles in all the colors of the Apple IIe's low resolution graphics, with a caption in inverse text. |

## atari-xl

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Sunburst](atari-xl/Sunburst) | 101 | Atari XL |  | Draws rays from the middle of the screen in three colors and plays a scale while the background changes, in Atari BASIC. |

## basic-80

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [3-D Tic-Tac-Toe](basic-80/games/3DTicTacToe) | 301 | Windows, Linux |  | Qubic: tic-tac-toe played on a 4 x 4 x 4 cube against the computer. You enter each move as a three-digit level, row and column number, and the computer answers by blocking your lines, completing its own, or taking a favorable square, with an option to print the board at any time. |

## basic-plus

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [3-D Plot](basic-plus/games/3DPlot) | 201 | Windows, Linux |  | Plots a three-dimensional surface, a smooth hill that fades out toward its edges, as rows of asterisks drawn on the text screen, with the parts hidden behind the hill left blank. |
| [Acey Ducey](basic-plus/games/AceyDucey) | 101 | Windows, Linux |  | Draws two cards from 2 through ace (jack, queen, king and ace count as 11 through 14), always with the lower card first, then asks how much you want to bet that a third card falls strictly between them. You start with 100 dollars; a bet of 0 skips the hand with a taunt, and the game ends when you lose your last dollar. |
| [Awari](basic-plus/games/Awari) | 301 | Windows, Linux |  | A computer version of Awari, an African pit-and-stones game. You and the computer take turns sowing stones around a board of twelve pits and two home pits, capturing the stones opposite when your last stone lands in an empty pit on your side. The computer shows the board after every move and varies its opening from game to game. |
| [Battle](basic-plus/games/Battle) | 301 | Windows, Linux |  | The computer hides six ships on a 6 by 6 grid, two each of three sizes, and shows a scrambled code of the fleet. You fire by entering column and row coordinates and try to sink them all while the program tracks your hits and misses. |
| [Battle of the Numbers](basic-plus/games/BattleOfTheNumbers) | 201 | Windows, Linux |  | A game of taking objects from a pile. You choose the size of the pile, the smallest and largest number of objects allowed per turn, whether taking the last object wins or loses, and who goes first. The computer then plays by a fixed arithmetic rule against you. |
| [Bombardment](basic-plus/games/Bombardment) | 201 | Windows, Linux |  | A two-player game against the computer on a grid of 25 numbered outposts. You secretly place four platoons, the computer places its own four, and then you take turns firing at one outpost each until one side has lost all four. |
| [Bombs Away](basic-plus/games/BombsAway) | 201 | Windows, Linux |  | A World War II bomber mission game: pick a side (Italy, the Allies, Japan or Germany), a target or aircraft and how many missions you have flown, and the computer decides whether you hit the target and survive the flak. |
| [Bounce](basic-plus/games/Bounce) | 201 | Windows, Linux |  | Plots the path of a bouncing ball. You give the time step, the starting velocity and how bouncy the ball is, and the program prints a chart of height against time with a zero for the ball at each strobe. |
| [Boxing](basic-plus/games/Boxing) | 201 | Windows, Linux |  | A three-round Olympic boxing match. You name both boxers and choose your man's best punch and his vulnerability; each round you pick a punch (full swing, hook, uppercut or jab) while the computer's boxer throws at random, and the points decide each round and the match. |
| [Bullfight](basic-plus/games/Bullfight) | 201 | Windows, Linux |  | A bullfight in text: you draw a bull of some quality, watch the picadores and toreadores do their work, make cape moves on each pass, then try for the kill, and the crowd awards you ears or boos you based on how you did. |
| [Bullseye](basic-plus/games/Bullseye) | 201 | Windows, Linux |  | Up to 20 players take turns throwing darts at a target with 10, 20, 30 and 40 point zones, choosing a fast, controlled or underarm throw each turn. The first to reach 200 points wins, and several players can win together if they pass 200 in the same round. |
| [Bunny](basic-plus/games/Bunny) | 201 | Windows, Linux |  | Prints a large picture of a bunny at the top of the screen, drawn with the letters B, U, N, N and Y repeated across its outline. |
| [Buzzword](basic-plus/games/Buzzword) | 101 | Windows, Linux |  | Prints three-word phrases of fancy education-style jargon that you can drop into reports and speeches. Type Y for another phrase or anything else to quit. |
| [Change](basic-plus/games/Change) | 101 | Windows, Linux |  | Asks for the cost of an item and the amount paid, then prints the change owed and how many ten dollar bills, five dollar bills, one dollar bills, half dollars, quarters, dimes, nickels and pennies make it up. |
| [Chemist](basic-plus/games/Chemist) | 101 | Windows, Linux |  | A short quiz game about diluting a fictitious acid: given a random amount of acid, you must say how much water to add so the mix is 7 parts water to 3 parts acid. Miss by more than five percent and you are dissolved, and you have nine lives. |
| [Chomp](basic-plus/games/Chomp) | 201 | Windows, Linux |  | A game of chomping a cookie for one or more human players. The cookie is a grid of up to 9 by 9 squares with a poisoned square in the upper left corner. Each turn a player names a square, and that square and everything below and to its right is eaten; whoever is forced to take the poison loses. |
| [Combat](basic-plus/games/Combat) | 201 | Windows, Linux |  | A war game against the computer: each side has 72000 soldiers, you split yours among army, navy and air force, then choose which branch to send into battle and how many men, and the program reports the results and decides who won. |
| [Craps](basic-plus/games/Craps) | 101 | Windows, Linux |  | Plays craps against the computer. You bet dollars and the computer throws the dice: a 7 or 11 wins, a 2, 3 or 12 loses, and anything else becomes your point, which must come up again before a 7. Your running total is tracked across rounds. |
| [Cube](basic-plus/games/Cube) | 201 | Windows, Linux |  | A game of crossing a 3 by 3 by 3 cube, with 27 locations, from corner 1,1,1 to corner 3,3,3 without stepping on one of five hidden mines. You type each move as three numbers, and you can bet money from a starting $500 on whether you make it. |
| [Depth Charge](basic-plus/games/DepthCharge) | 101 | Windows, Linux |  | You captain a destroyer hunting a submarine hidden in a cube of water. You drop depth charges by giving three coordinates, and sonar tells you which direction and depth the shot missed by, until you find the sub or run out of charges. |
| [Dice](basic-plus/games/Dice) | 101 | Windows, Linux |  | Rolls a pair of dice as many times as you ask and prints a table of how many times each total from 2 to 12 came up, so you can see the shape of the distribution. |
| [Digits](basic-plus/games/Digits) | 201 | Windows, Linux |  | A guessing game in which you write 30 digits (0, 1 or 2) at random on paper and type them in ten at a time. The computer tries to predict each next digit from what you typed before, and you see whether it beats the one-in-three chance of luck. |
| [Even Wins](basic-plus/games/EvenWins) | 201 | Windows, Linux |  | A two-person game with 27 marbles. You and the computer take turns removing one to four marbles, and whoever ends with an even number of marbles in total wins. The computer plays by a fixed strategy that depends on how many marbles are left and whether your total so far is odd or even. |
| [Even Wins 2](basic-plus/games/EvenWins2) | 201 | Windows, Linux |  | A game of taking chips from a pile: you and the computer alternate taking one to four chips, and whoever ends up with an even number of chips wins. The computer starts knowing only the rules and learns from its losses, so it gets harder to beat after a number of games. |
| [Football](basic-plus/games/Football) | 301 | Windows, Linux |  | A text version of Dartmouth football: you name an opponent, call plays (runs, passes, punt, quick kick or place kick) each down, and the computer runs the other team, keeping down, field position, penalties and the score. |
| [Football 2](basic-plus/games/Football2) | 301 | Windows, Linux |  | A two-person football game in which each team has a scrambled chart of 20 numbered plays. Both players choose an offensive and a defensive play number each down, and similar choices gain few yards. It supports punts, field goals, touchdowns, safeties and a score limit that ends the game. |
| [Fur Trader](basic-plus/games/FurTrader) | 201 | Windows, Linux |  | You lead a French fur trading expedition in 1776 with 190 pelts (mink, beaver, ermine and fox) and $600. You choose which of three forts to sell at, facing different prices, supply costs and dangers, then decide whether to trade again the next year. |
| [Golf](basic-plus/games/Golf) | 301 | Windows, Linux |  | An eighteen-hole round of golf with commentary. You give your handicap and your worst problem (hook, slice, distance, traps or putting), then pick a club for each shot, gauge a percentage of a full swing near the green, and putt, while the program reports fairway, rough, trees, water, traps and out of bounds. |
| [Gomoko](basic-plus/games/Gomoko) | 201 | Windows, Linux |  | A five-in-a-row game on an N by N board, N from 7 to 19. You play 1's by typing row and column, the computer plays 2's, and the board is printed after each computer move. The program does not announce a winner, so you check the board yourself; type -1,-1 to quit. |
| [Guess](basic-plus/games/Guess) | 101 | Windows, Linux |  | The computer picks a secret number between 1 and a limit you choose, you keep guessing and it says too low or too high, then it tells you how your number of tries compares with the best possible. |
| [Gunner](basic-plus/games/Gunner) | 201 | Windows, Linux |  | You are an artillery officer giving the elevation, in degrees, for a gun to hit a target at a distance chosen by the computer. A shot within 100 yards destroys the target, and you have five targets to clear, with at most five shots at each. |
| [Hammurabi](basic-plus/games/Hammurabi) | 201 | Windows, Linux |  | You rule ancient Sumeria for ten years, deciding each year how many acres of land to buy or sell, how much grain to feed the people, and how many acres to plant. Famine, rats and plague threaten you, and at the end you are rated on how many people starved and how much land each person has. |
| [Hello](basic-plus/games/Hello) | 101 | Windows, Linux |  | A conversation with a make-believe computer psychologist. It asks your name, asks if you are enjoying yourself, and offers advice on sex, health, money or job problems, then charges you five dollars for the advice and asks if you left the money. |
| [Hi I-Q](basic-plus/games/HiIQ) | 201 | Windows, Linux |  | The classic peg solitaire puzzle on a cross-shaped board of 33 holes. You jump one peg over a neighbor into an empty hole, removing the neighbor, and try to finish with one peg. The program checks your move, redraws the board and detects when no moves remain. |
| [Hi-Lo](basic-plus/games/HiLo) | 101 | Windows, Linux |  | A number guessing game. The computer picks a secret jackpot between 1 and 100 dollars, you have six guesses with too high or too low hints, and a win adds the jackpot to your winnings and lets you play again. |
| [Horse Race](basic-plus/games/HorseRace) | 301 | Windows, Linux |  | A betting game for up to ten players. A table shows eight horses with their odds, each player names a horse and a wager, and the race is then printed down the page as the horses advance in random bursts. Winners are paid the odds times their bet. |
| [Hurkle](basic-plus/games/Hurkle) | 101 | Windows, Linux |  | A hidden creature, the hurkle, sits on a 10 by 10 grid; you have five tries to guess its position as a pair of numbers, and after each wrong guess the computer tells you which compass directions to look in. |
| [Kinema](basic-plus/games/Kinema) | 101 | Windows, Linux |  | A physics drill about a ball thrown straight up. The program gives a random starting speed and asks how high it goes, how long until it returns, and its speed after a given time. Answers within 15 percent count as correct, and your score out of 3 is shown. |
| [Life for Two](basic-plus/games/LifeForTwo) | 301 | Windows, Linux |  | A two-player version of Conway's Life on a 5 by 5 board: each player places three starting pieces, then the players take turns adding one piece while the colonies grow and die by the Life rules, until one side is wiped out or both are. |
| [Literature Quiz](basic-plus/games/LiteratureQuiz) | 101 | Windows, Linux |  | A four-question multiple-choice quiz on children's literature, covering Pinocchio, Bugs Bunny, The Wizard of Oz and Snow White. You type 1 to 4 for each answer, the program tells you whether you were right, and a final comment depends on your score. |
| [Lunar Landing](basic-plus/games/LunarLanding) | 301 | Windows, Linux |  | A text-based lunar module landing simulation. Each turn you enter a time interval, a percent of engine thrust and an attitude angle, and the program shows height, distance from the landing site, speeds and fuel, until you land softly, crash, run out of fuel or are lost in space. |
| [Lunar Landing 2](basic-plus/games/LunarLanding2) | 301 | Windows, Linux |  | A text simulation of landing an Apollo capsule. Every 10 seconds you set the retro rocket burn rate from 0 to 200 pounds of fuel per second, watching altitude, speed and fuel, and try to touch down gently before the fuel runs out. |
| [Lunar Landing 3](basic-plus/games/LunarLanding3) | 201 | Windows, Linux |  | You pilot a lunar module down from 1000 feet at 50 feet per second with 150 units of fuel; each second you enter how much fuel to burn, and the program reports height, speed and fuel and plots your height until you touch down, softly or not. |
| [Math Dice](basic-plus/games/MathDice) | 101 | Windows, Linux |  | A math drill that shows two dice as pictures made of characters, one after the other, and asks you for the total. You get two tries before the program tells you the answer, and then the dice roll again until you press Control-C. |
| [Mugwump](basic-plus/games/Mugwump) | 201 | Windows, Linux |  | Four mugwumps are hidden on a 10 by 10 grid and you have ten tries to find them. Each guess is a pair of coordinates, and the program tells you how far that guess is from every mugwump still hidden. |
| [Nicomachus](basic-plus/games/Nicomachus) | 101 | Windows, Linux |  | You think of a number from 1 to 100 and give the remainders when it is divided by 3, 5 and 7; the computer works out your number and asks whether it is right. |
| [Nim](basic-plus/games/Nim) | 301 | Windows, Linux |  | The classic game of Nim, played with several piles of objects. You choose whether the winner takes or avoids the last object, set the number and size of piles, and take turns with the computer, which plays by the binary strategy when it can. |
| [Number](basic-plus/games/Number) | 101 | Windows, Linux |  | A guessing game of chance. You start with 100 points and guess a number from 1 to 5. The computer draws five random numbers, and which one you match decides whether you gain, lose, double or halve your points. You win when you pass 500. |
| [One Check](basic-plus/games/OneCheck) | 201 | Windows, Linux |  | A solitaire checker puzzle. Forty-eight checkers fill the board except for an empty square block in the middle, and you remove them by diagonal jumps, naming the square to jump from and to. The board is reprinted after each move, and the game ends when you enter 0, reporting your jumps and the pieces left. |
| [Orbit](basic-plus/games/Orbit) | 201 | Windows, Linux |  | You are defending a planet from a cloaked Romulan ship in a circular orbit at an unknown height and speed. Each hour you fire a photon bomb at an angle and distance you pick, and you are told how far it exploded from the ship. You have seven hours to land a bomb within 5,000 miles. |
| [Pizza](basic-plus/games/Pizza) | 201 | Windows, Linux |  | A pizza delivery game: the program prints a map of a small town with sixteen houses lettered A to P, then five times a customer calls and you must tell the driver the grid coordinates of that house. |
| [Queen](basic-plus/games/Queen) | 201 | Windows, Linux |  | A chessboard game with a single queen that can move only left, down, or diagonally down and to the left. You and the computer alternate moves, and whoever moves the queen into the lower left corner wins. You start by placing the queen anywhere on the top row or right-hand column. |
| [Reverse](basic-plus/games/Reverse) | 201 | Windows, Linux |  | A puzzle in which the computer shuffles the numbers 1 to 9 into random order and you try to sort them into ascending order. Each move you say how many numbers, counting from the left, to reverse, and the program reports how many moves you took. |
| [Rock, Scissors, Paper](basic-plus/games/RockScissorsPaper) | 101 | Windows, Linux |  | The classic hand game: you say how many games to play (up to 10), choose 3 for rock, 2 for scissors or 1 for paper each round, and the computer picks at random and tells you who won, with a final score. |
| [Russian Roulette](basic-plus/games/RussianRoulette) | 101 | Windows, Linux |  | A very short game of chance. You take turns spinning a revolver cylinder and pulling the trigger. Each pull has a one in six chance of a bang. If you get past ten pulls, you win, and you can also give up and be called a chicken. |
| [Salvo](basic-plus/games/Salvo) | 301 | Windows, Linux |  | Battleship played with salvos. You place your ships (a battleship, a cruiser and two destroyers) on a 10 by 10 grid by typing their coordinates while the computer hides its own fleet at random; each side fires several shots per turn, and the number of shots depends on the ships still afloat. |
| [Sine Wave](basic-plus/games/SineWave) | 101 | Windows, Linux |  | Prints the words CREATIVE and COMPUTING on alternating lines, each indented by a sine function, so the words trace a wave down the page. |
| [Slots](basic-plus/games/Slots) | 101 | Windows, Linux |  | A slot machine simulator. You bet from 1 to 100 dollars and pull the arm, three reels stop on bar, bell, orange, lemon, plum or cherry, and pairs, triples and bars pay out. Your total winnings or losses are kept as you play. |
| [Splat](basic-plus/games/Splat) | 201 | Windows, Linux |  | A parachute jump simulation. You set (or let the computer choose) your terminal velocity and the planet's gravity, then say how many seconds to free fall before opening the chute. Wait too long and you go splat; open it low and the program ranks your jump against earlier jumps in the same session. |
| [Stock Market](basic-plus/games/StockMarket) | 301 | Windows, Linux |  | A stock market simulation with five fictional companies (IBM, RCA, LBJ, ABC and CBS). You start with 10,000 dollars and each day type a number of shares to buy (positive) or sell (negative) for each stock. A 1 percent brokerage fee is charged, prices then change at random, and your total assets are reported. |
| [Synonym](basic-plus/games/Synonym) | 201 | Windows, Linux |  | A vocabulary drill: the computer shows a word and you type a synonym for it; typing HELP gives you one, and a correct answer earns a random word of praise, until all ten word groups have been used. |
| [Target](basic-plus/games/Target) | 201 | Windows, Linux |  | You are the weapons officer on the Starship Enterprise, shooting at a target in three-dimensional space. The program gives angles and an estimated distance, you fire by entering an X angle, a Z angle and a distance, and it tells you how far and in which direction you missed until you score a hit. |
| [Tic Tac Toe](basic-plus/games/TicTacToe) | 201 | Windows, Linux |  | The computer plays tic tac toe, and always goes first. The board is numbered in a spiral, and you type the number of the square you want. The computer follows a fixed plan and announces either that it wins or that the game is a draw. |
| [Tower](basic-plus/games/Tower) | 201 | Windows, Linux |  | The Towers of Hanoi puzzle for 1 to 7 disks. You move disks one at a time between three needles, never putting a larger disk on a smaller one, and the program draws the three towers with asterisks after each move and reports your move count. |
| [Train](basic-plus/games/Train) | 101 | Windows, Linux |  | Generates a word problem about a car and a train traveling the same trip at different speeds, asks how long the trip takes by car, and tells you how far off your answer was. |
| [War](basic-plus/games/War) | 201 | Windows, Linux |  | The card game of War. You and the computer each turn up one card from a shuffled deck of 52, and the higher card wins a point. Cards are shown as suit and rank, such as S-7 for the seven of spades, and you can stop at any time or play through the whole deck. |
| [Weekday](basic-plus/games/Weekday) | 201 | Windows, Linux |  | You give today's date and a date of interest, such as a birthday. The program tells you the day of the week for that date (it declines dates before 1582), warns of Friday the thirteenth, gives an age in years, months and days, and estimates how long you have spent sleeping, eating and working or playing. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Times Table](basic-plus/learning/TimesTable) | 101 | Windows, Linux |  | A multiplication table, written the way almost any line-numbered BASIC would accept it: line numbers, PRINT, INPUT, FOR and IF only. |

## c64

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Color Bars](c64/ColorBars) | 101 | Commodore 64 |  | Paints a bar in each of the Commodore 64's colors, then plays a scale on the SID chip while the border changes. |

## console

### audio

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Continuous Tone](console/audio/ContinuousTone) | 201 | Windows only |  | Plays a steady 440 Hz tone through the Windows WaveOut API by keeping several buffers in flight, and lists the sound devices. |
| [Mod Extract](console/audio/ModExtract) | 201 | Windows, Linux, macOS |  | Pulls the instrument samples out of Amiga tracker (`.mod`) music files and saves each one as a WAV file. |
| [Play to WAV](console/audio/Play2Wav) | 301 | Windows, Linux, macOS |  | Turns GW-BASIC PLAY strings into a WAV file, with three voices, volume, tempo and a choice of waveform. |
| [RTTTL to PLAY](console/audio/Rtttl2Play) | 201 | Windows, Linux, macOS |  | Converts a ringtone in RTTTL format into a numbered BASIC program of `PLAY` statements. |
| [Synth1](console/olc/audio/Synth1) | 101 | Windows only |  | Plays a single sine wave at the pitch of the key you press, with no envelope and no polyphony. |
| [Synth2](console/olc/audio/Synth2) | 201 | Windows only |  | Adds a choice of waveforms (sine, square, triangle, two kinds of saw and noise) and an ADSR envelope, so a note swells and fades like an instrument. |
| [Synth3](console/olc/audio/Synth3) | 201 | Windows only |  | Turns the oscillators into instruments (a bell and a harmonica) and plays several notes at once. |
| [Synth4](console/olc/audio/Synth4) | 301 | Windows only |  | Adds drum instruments and a sequencer that loops a beat while you play, and reaches the sound card through the Windows WaveOut API. |
| [Thread Player](console/audio/ThreadPlayer) | 301 | Windows only |  | A BASIC-style SOUND command that plays tones in the background on a second thread. |
| [Thread Player Ring](console/audio/ThreadPlayerRing) | 301 | Windows only |  | The background SOUND player again, with a ring of buffers that the sound card hands back through a callback. |
| [Two Second Tone](console/audio/TwoSecondTone) | 201 | Windows only |  | Plays a 440 Hz tone for two seconds through the Windows WaveOut API. |
| [WASAPI](console/audio/Wasapi) | 301 | Windows only |  | Reaches the Windows audio system through COM: finds the default sound device and activates its audio client. |
| [Wave Out Buffered](console/audio/WaveOutBuffered) | 301 | Windows only |  | A one-octave keyboard played through WaveOut, with the sound generated a buffer at a time. |
| [Wave Out File](console/audio/WaveOutFile) | 301 | Windows only |  | Plays a WAV file through the Windows WaveOut API, reading the format from the file header. |

### classics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Acey Ducey](console/classics/AceyDucey) | 101 | Windows, Linux, macOS |  | The card game Acey-Ducey from *BASIC Computer Games*. |
| [Amazing](console/classics/Amazing) | 201 | Windows, Linux, macOS |  | The maze generator AMAZING from *BASIC Computer Games*. |
| [Cube](console/classics/Cube) | 201 | Windows, Linux, macOS |  | The game CUBE from *BASIC Computer Games*. |

### dotnet

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [File System Watcher](console/dotnet/FileSystemWatcher) | 101 | Windows, Linux, macOS |  | Watches a folder and prints a line each time a text file in it is created, changed, renamed or deleted. |
| [Json101](console/dotnet/Json101) | 101 | Windows, Linux, macOS |  | Reads JSON from a web service and works with it: how many times each release of a GitHub project has been downloaded. |

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Cave Diver](console/olc/games/CaveDiver) | 301 | Windows only |  | A tiny game in which you fall down a winding cave and steer with the arrow keys to stay inside it. |
| [Snake](console/olc/games/Snake) | 201 | Windows only |  | The classic snake game, drawn in the console with a character buffer. |
| [Tetris](console/olc/games/Tetris) | 201 | Windows only |  | Tetris in the console, with the pieces and the playing field kept in plain arrays. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Hello, World](console/learning/HelloWorld) | 101 | Windows, Linux, macOS |  | The smallest complete Visual Basic program: print a line, ask for a name and greet the person. |

### programming

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Quick Sort, the short way](console/programming/QSortModern) | 201 | Windows, Linux, macOS |  | Quicksort in a handful of lines using LINQ, in the style of the two-line version in Haskell. |
| [Sort Test](console/programming/SortTest) | 101 | Windows, Linux, macOS |  | Two simple sorts, an exchange sort and a bubble sort, run on the same 1000 random numbers and timed. |
| [Tiny BASIC](console/programming/TinyBASIC) | 301 | Windows, Linux, macOS |  | A small Tiny BASIC interpreter written in Visual Basic. |

### scripting

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Embedding Lua](console/olc/scripting/EmbeddingLua) | 201 | Windows, Linux, macOS | [NLua](https://www.nuget.org/packages/NLua) | Runs a Lua script from a Visual Basic program: reads values the script sets, calls a Lua function and lets the script call back into Visual Basic. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Compare Folders](console/tools/CompareFolders) | 101 | Windows, Linux, macOS |  | Compares two folders, including everything inside them, and lists what only one of them has and which files differ in size. |

### tui

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Terminal UI](console/tui/Tui) | 201 | Windows, Linux, macOS | [Terminal.Gui](https://www.nuget.org/packages/Terminal.Gui) | A small text-mode application with a menu bar, a window with controls, message boxes and a status bar, using the [Terminal.Gui](https://www.nuget.org/packages/Terminal.Gui) library. |

## dartmouth

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Name Sort](dartmouth/NameSort) | 101 | Windows, Linux |  | Sorts five pioneers of computing into order and spells each name out as character codes, in Dartmouth BASIC's 4th edition of 1968. |
| [Quadratic Roots](dartmouth/QuadraticRoots) | 101 | Windows, Linux |  | Solves a list of quadratic equations in Dartmouth's first BASIC, from May 1964, and says when there is no real root. |
| [Sales Table](dartmouth/SalesTable) | 101 | Windows, Linux |  | Reads what three salesmen sold of four products into a table and totals each row, in Dartmouth BASIC's 2nd edition of October 1964. |

## family

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Guess the Word](family/GuessTheWord) | 101 | Windows, Linux |  | A letter guessing game for Nintendo's Family BASIC: find the hidden word before four misses. |

## gw

### graphics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [CGA Graphics](gw/graphics/CgaGraphics) | 101 | Windows, Linux |  | The Color Graphics Adapter in GW-BASIC: SCREEN 1 gives 320 x 200 pixels and four colors at a time. Draws circles, a frame and a sine wave. |
| [EGA Graphics](gw/graphics/EgaGraphics) | 101 | Windows, Linux |  | The Enhanced Graphics Adapter in GW-BASIC: SCREEN 9 gives 640 x 350 pixels and 16 colors at a time. Draws all 16 colors as bars and a set of concentric circles. |
| [TGA Graphics](gw/graphics/TgaGraphics) | 101 | Windows, Linux |  | The Tandy Graphics Adapter of the Tandy 1000 in Tandy GW-BASIC: SCREEN 5 gives 320 x 200 pixels and 16 colors. Draws the 16 colors, a fan of lines and a circle. |

## pdq

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Keep Going](pdq/KeepGoing) | 101 | Windows, Linux |  | Asks DOS two questions and then makes mistakes on purpose, to show how a P.D.Q. program carries on and reads ERR. |

## qbasic

### graphics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Palette Bars](qbasic/graphics/PaletteBars) | 101 | Windows, Linux |  | Draws one vertical bar for each of the 256 colors of the 320x200 graphics screen. |
| [Sine Wave](qbasic/graphics/SineWave) | 101 | Windows, Linux |  | Plots y = SIN(x) across the screen in 640x480 graphics with LINE and PSET. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Guess the Number](qbasic/learning/GuessTheNumber) | 101 | Windows, Linux |  | The computer thinks of a number from 1 to 100 and says too high or too low until you find it. Shows RANDOMIZE, RND, DO...LOOP and IF...ELSEIF. |
| [Hello, World](qbasic/learning/HelloWorld) | 101 | Windows, Linux |  | The smallest complete QBasic program: clear the screen, print a line, ask for a name and greet the person. |
| [Line Numbers](qbasic/learning/LineNumbers) | 101 | Windows, Linux |  | The same kind of loop written the old way, with a number on every line as in GW-BASIC and the first BASICs. QBasic still reads it. |

### sound

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Play a Scale](qbasic/sound/PlayScale) | 101 | Windows, Linux |  | Plays a C major scale with PLAY, using its tempo, octave and note-length commands. |
| [Siren](qbasic/sound/Siren) | 101 | Windows, Linux |  | A two-tone siren made with SOUND, which takes a frequency in hertz and a length in clock ticks. |

## qbasicpro

### sound

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [FM Melody](qbasicpro/sound/FmMelody) | 201 | Windows, Linux |  | Plays a short tune on the Sound Blaster's FM chip, one note at a time, with the low level driver of the Sound Blaster Developer Kit (SBDK), which QBasic Pro has built in. |

## quickvb

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Gorilla](quickvb/games/Gorilla) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility), [QB.Compatibility.Sdl](https://www.nuget.org/packages/QB.Compatibility.Sdl) | Microsoft's QBasic Gorillas, a two-player game in which two gorillas on a city skyline throw exploding bananas at each other. |
| [Nibbles](quickvb/games/Nibbles) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility), [QB.Compatibility.Sdl](https://www.nuget.org/packages/QB.Compatibility.Sdl) | Microsoft's QBasic Nibbles, a snake game for one or two players, converted to Visual Basic. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [RemLine](quickvb/tools/RemLine) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility) | Microsoft's QBasic line-number removal utility, converted to Visual Basic. |

## secb

### graphics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [High-Resolution Color](secb/graphics/HiResColor) | 201 | Windows, Linux |  | Super Extended Color BASIC on the Color Computer 3: HSCREEN 2 gives 320 x 192 pixels and 16 colors at once, chosen from 64 with PALETTE. |

## trs3

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Bouncing Ball](trs3/BouncingBall) | 101 | Windows, Linux |  | A dot bounces around a walled box drawn in the Model III's block graphics, counting every wall it hits. |

## trs4

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Welcome to the Model 4](trs4/Welcome) | 101 | Windows, Linux |  | A title screen for the TRS-80 Model 4: a banner in reverse video, four tones from the speaker and a greeting by name. |

## vbpge

### 3d

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Raytracing Tex](vbpge/3d/RaytracingTex) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A ray tracer that draws six reflective spheres over a checkered floor and a sky gradient, one pixel at a time. |

### backends

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Android Backend](vbpge/backends/BackendAndroid) | 301 | Android | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an Android app, using .NET for Android (the Android API itself) rather than a UI framework, so a game runs on a phone or tablet. |
| [Avalonia Backend](vbpge/backends/BackendAvalonia) | 301 | Windows, Linux, macOS | [Avalonia](https://www.nuget.org/packages/Avalonia), [Avalonia.Desktop](https://www.nuget.org/packages/Avalonia.Desktop), [Avalonia.Themes.Fluent](https://www.nuget.org/packages/Avalonia.Themes.Fluent), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary [Avalonia](https://www.nuget.org/packages/Avalonia) window, so a game runs on Windows, Linux or macOS through the Avalonia UI toolkit instead of the library's own window code. |
| [Browser Backend](vbpge/backends/BackendBrowser) | 301 | WebAssembly | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Runs the engine in a web page on .NET's WebAssembly runtime, with the window being a `<canvas>` and the frame drawn by the library's built-in browser backend. |
| [Direct3D 11 Backend](vbpge/backends/BackendD3d11) | 301 | Windows only | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs a Direct3D 11 renderer into the library's own Windows window, drawing each frame as a texture on one triangle. |
| [EGL Backend](vbpge/backends/BackendEgl) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws the engine's frame with OpenGL ES 2 through EGL, the graphics API of the Raspberry Pi, Android and embedded Linux. |
| [FNA Backend](vbpge/backends/BackendFna) | 301 | Windows, Linux, macOS | [FNA.NET](https://www.nuget.org/packages/FNA.NET), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into FNA, a free reimplementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen. |
| [Framebuffer Backend](vbpge/backends/BackendFramebuffer) | 301 | Linux | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Runs the engine on the Linux console with no window system at all, showing the frame through DRM/KMS or the older `/dev/fb0` framebuffer. |
| [GDI Backend](vbpge/backends/BackendGdi) | 301 | Windows only | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs a plain Windows GDI renderer into the library's own Windows window, with no OpenGL and no graphics library of any kind. |
| [GLUT Backend](vbpge/backends/BackendGlut) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into GLUT, which owns the window, the input and the main loop, with the frame drawn by fixed-function OpenGL. |
| [Headless Backend](vbpge/backends/BackendHeadless) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A backend with no window and no display at all: it feeds a tiny game scripted key presses and prints the frame it drew as text. |
| [MonoGame Backend](vbpge/backends/BackendMonoGame) | 301 | Windows, Linux, macOS | [MonoGame.Framework.DesktopGL](https://www.nuget.org/packages/MonoGame.Framework.DesktopGL), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into MonoGame, a free implementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen. |
| [OpenGL 1.x Backend](vbpge/backends/BackendGl1x) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws each frame with the fixed-function OpenGL 1.x pipeline, the way olcPixelGameEngine does, on the library's own X11 window. |
| [OpenGL 3.3 Backend](vbpge/backends/BackendGl33) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws each frame with an OpenGL 3.3 core profile renderer (shaders and a vertex array) on the library's own Windows or X11 window. |
| [OpenSilver Backend](vbpge/backends/BackendOpenSilver) | 401 | WebAssembly | [OpenSilver](https://www.nuget.org/packages/OpenSilver), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into [OpenSilver](https://www.nuget.org/packages/OpenSilver), which runs Silverlight and WPF style applications in a web browser on .NET's WebAssembly runtime, so the engine's screen becomes a piece of an OpenSilver page. |
| [OpenTK Backend](vbpge/backends/BackendOpenTK) | 301 | Windows, Linux, macOS | [OpenTK](https://www.nuget.org/packages/OpenTK), [Silk.NET.OpenAL.Soft.Native](https://www.nuget.org/packages/Silk.NET.OpenAL.Soft.Native), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into [OpenTK](https://www.nuget.org/packages/OpenTK), a .NET wrapper for GLFW and OpenGL, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about OpenTK. |
| [Raylib Backend](vbpge/backends/BackendRaylib) | 301 | Windows, Linux, macOS | [Raylib-cs](https://www.nuget.org/packages/Raylib-cs), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into Raylib, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about Raylib. |
| [SDL2 Backend](vbpge/backends/BackendSdl2) | 301 | Windows, Linux, macOS | [ppy.SDL2-CS](https://www.nuget.org/packages/ppy.SDL2-CS), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into SDL2, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about SDL2. |
| [Silk.NET Backend](vbpge/backends/BackendSilk) | 301 | Windows, Linux, macOS | [Silk.NET.Input](https://www.nuget.org/packages/Silk.NET.Input), [Silk.NET.OpenGL](https://www.nuget.org/packages/Silk.NET.OpenGL), [Silk.NET.Windowing](https://www.nuget.org/packages/Silk.NET.Windowing), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into Silk.NET, which creates the window, delivers the input and gives access to OpenGL, so the library itself knows nothing about Silk.NET. |
| [Uno Platform Backend](vbpge/backends/BackendUno) | 301 | Windows, Linux, macOS | [SkiaSharp](https://www.nuget.org/packages/SkiaSharp), [SkiaSharp.NativeAssets.Linux](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Linux), [SkiaSharp.NativeAssets.Win32](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Win32), [Uno.WinUI](https://www.nuget.org/packages/Uno.WinUI), [Uno.WinUI.Graphics2DSK](https://www.nuget.org/packages/Uno.WinUI.Graphics2DSK), [Uno.WinUI.Runtime.Skia.Win32](https://www.nuget.org/packages/Uno.WinUI.Runtime.Skia.Win32), [Uno.WinUI.Runtime.Skia.X11](https://www.nuget.org/packages/Uno.WinUI.Runtime.Skia.X11), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary Uno Platform window, so a game runs on Windows or Linux through WinUI's API instead of the library's own window code. |
| [Wayland Backend](vbpge/backends/BackendWayland) | 301 | Linux | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A native Wayland window written with only `libwayland-client`: an xdg-shell toplevel, frames copied into shared-memory buffers, and pointer and keyboard input. |
| [WinUI 3 Backend](vbpge/backends/BackendWinUI3) | 301 | Windows only | [Microsoft.Windows.SDK.BuildTools](https://www.nuget.org/packages/Microsoft.Windows.SDK.BuildTools), [Microsoft.WindowsAppSDK](https://www.nuget.org/packages/Microsoft.WindowsAppSDK), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary WinUI 3 window from the Windows App SDK, so a game runs through Windows' own UI framework instead of the library's window code. |
| [WPF Backend](vbpge/backends/BackendWpf) | 301 | Windows only | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary WPF window, so a game runs inside the Windows presentation framework instead of the library's own window code. |

### demos

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [BLoad](vbpge/demos/BLoad) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Loads old QuickBASIC and PC-game picture files saved with BSAVE (the EGA and CGA GET fragments, full-screen TDP pictures and font files) and shows one of them on a pixel screen. |
| [BSave](vbpge/demos/BSave) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Code for reading and writing QuickBASIC SCREEN 13 pictures in the BSAVE format, using a 256 color palette and a `Sprite`. |
| [Camera Demo](vbpge/demos/CameraDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A little hero walks about a world four times the size of the screen, while a 2D camera follows it in the mode you pick. |
| [Color Computer Screen](vbpge/demos/CoCo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of the startup screen of a Tandy Color Computer running Disk Extended Color BASIC 2.1: the banner, the OK prompt and a cursor that cycles through the machine's colors. |
| [Console Demo](vbpge/demos/ConsoleDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A bouncing ball that you control from the engine's own in-window console. |
| [Decal Demo](vbpge/demos/DecalDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Decals and layers: a picture drawn as a shape that can be turned, scaled, warped, tinted and blended, over a background layer that sways. |
| [Geometry Demo](vbpge/demos/GeometryDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A circle that follows the mouse over four shapes, showing which shapes it overlaps, where outlines cross and where a ray bounces. |
| [GW-BASIC Screen](vbpge/demos/GwBasic) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of the startup screen of GW-BASIC 3.23 in 80 by 25 text mode: the banner, the Ok prompt, the function key bar along the bottom and a blinking cursor. |
| [Hardware 3D Demo](vbpge/demos/Hardware3DDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Three textured cubes turn at different distances, drawn with a perspective projection, a depth buffer and face culling. |
| [Key Test](vbpge/demos/KeyTest) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An on-screen keyboard that lights each key while you hold it, shows the Caps Lock and Num Lock states, and lists the most recent key events. It is a quick way to see exactly what the engine reports for your keyboard. |
| [Layer List Demo](vbpge/demos/LayerListDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A layers panel like the one in an image editor: a list of colored layers with one selected, which you can reorder, add to and remove from. |
| [Mod Demo](vbpge/demos/ModDemo) | 301 | Windows, Linux, macOS, WebAssembly | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A module player in the spirit of MOD4WIN, the Windows tracker player of the 1990s, with a WinAmp style playlist editor. |
| [MP3 Demo](vbpge/demos/Mp3Demo) | 301 | Windows, Linux, macOS, WebAssembly | [NLayer](https://www.nuget.org/packages/NLayer), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An MP3 player that shows how to teach the sound engine a file format it does not have. |
| [Multi Window Demo](vbpge/demos/MultiWindowDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A launcher window that opens other windows. Each one is an ordinary [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) program of its own, with its own animation and its own keyboard and mouse input. It is an exploration of what the library does today when several engines live in one process, so each window shows how many keys and clicks it received and the launcher lists what the windows report. |
| [Network Demo](vbpge/demos/NetworkDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small chat over the Network extension: a server and clients that pass messages over TCP. |
| [Orbit Camera Demo](vbpge/demos/OrbitCameraDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of textured cubes seen through an orbit camera or a first person camera, with the cube and the floor point under the mouse found by sending a ray through the screen. |
| [Pop-Up Menu Demo](vbpge/demos/PopUpMenuDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Game style pop-up menus: nested tables, a scrolling panel, a disabled item and items with ID numbers, drawn from a small sprite sheet. |
| [Quad Tree Demo](vbpge/demos/QuadTreeDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Thousands of small squares drift around the window while a quad tree answers the question "which of them are inside this rectangle?", timed against a plain loop over all of them. |
| [QuickGui Demo](vbpge/demos/QuickGuiDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Every control of the QuickGui extension in one window: labels, a button, a check box, a slider, a text box, a list box, image buttons and a file-open dialog. |
| [Ray Cast Demo](vbpge/demos/RayCastDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first-person walk through a tile map, drawn by ray casting with the RayCastWorld extension, with barrels you can push around. |
| [SCREEN 2 Demo](vbpge/demos/Screen2) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of a QBasic program screen in 80 by 25 text mode: a "Primality Test" display with counters that tick up and a selection box that moves between three options. |
| [Shader Demo](vbpge/demos/ShaderDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Pixel shaders with the Shade extension: a picture is run through an effect on the graphics card and the result is drawn next to the original. |
| [Sound Demo](vbpge/demos/SoundDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The Sound extension without any sound files: a small keyboard synth, samples built in memory, a looping hum and a filter, with a scope that draws what is playing. |
| [Splash Demo](vbpge/demos/SplashDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A splash screen shown before the program starts: the engine logo holds, shakes and bursts apart for about five seconds, then the program's own updates begin. |
| [Split Screen Demo](vbpge/demos/SplitScreenDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Manual rendering: the program draws the frame itself, in pieces, to show two views of the same turning cube side by side, one from the front and one from the top. |
| [Sprite Test](vbpge/demos/SpriteTest) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand small sprites jitter over a tiled background, a simple test of how fast the engine draws sprites with transparency. |
| [Transformed View Demo](vbpge/demos/TransformedViewDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A tile map you can pan and zoom, drawn in world units with a `TileTransformedView` so that decals, circles, a sprite and text all follow the view. |
| [Window Icon](vbpge/demos/WindowIcon) | 101 | Windows, Linux, macOS, WebAssembly | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Changes the program's window icon while it runs, using one call, `SetWindowIcon`, with a sprite drawn in code, a clock redrawn every second, or an image file. |
| [Window Mode Demo](vbpge/demos/WindowModeDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The two window options of `Construct`, cohesion and a real window, so you can resize the window and see how each one behaves. |
| [Wireframe Demo](vbpge/demos/WireframeDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Hierarchical wireframe models with the Wireframe extension: a gear on a base, a two-segment arm hanging off the gear's rim and a small hand at the arm's tip, where every child turns with its parent. |

### emulators

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [CHIP-8](vbpge/emulators/Chip8) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An interpreter for the CHIP-8 virtual machine: it loads a ROM into 4 KB of memory and runs it on a 64 by 32 pixel display. |

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Asteroids](vbpge/olc/games/Asteroids) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The classic arcade game: fly a wireframe ship, shoot the asteroids and watch them split into smaller ones. |
| [Breakout](vbpge/games/Breakout2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A Breakout clone modeled on the Atari 2600 version: six rows of colored bricks, a four-section paddle that decides the rebound, a ball that speeds up as you play, and a score and lives counter drawn with hand-made digits. |
| [Breakout](vbpge/olc/games/Breakout) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A short Breakout game: a bat, a ball and a wall of blocks drawn from a text map of the level. |
| [Car Crime City 1](vbpge/olc/games/CarCrimeCity1) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The first part of a top-down city game in 3D: a city of buildings and roads you edit with the mouse, and a car you drive around it. |
| [Car Crime City 2](vbpge/olc/games/CarCrimeCity2) | 301 | Windows, Linux, macOS | [NLua](https://www.nuget.org/packages/NLua), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The second part of the top-down city game: a larger, multi-file version with an editable 3D city, loaded models and textures, and cars and pedestrians that drive and walk around on their own. |
| [Catrun](vbpge/games/Catrun) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small cat animation: a 32 by 13 pixel running cat, stored as a table of numbers, crosses the screen one frame at a time. |
| [Kimmie Fish](vbpge/games/KimmieFish) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Two fish, each built from short colored line segments, swim across the screen in opposite directions, changing color and height each time they wrap around. |
| [Minimaze](vbpge/games/Minimaze) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first-person maze walker built on a raycaster: walls of different colors are drawn as vertical stripes, one for each column of the screen. |
| [Procedural Generation Universe](vbpge/olc/games/ProcGenUniverse) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A galaxy generated from nothing but coordinates: scroll through an endless field of stars and click one to see its planets and moons. |
| [Retro Arcade Racer](vbpge/olc/games/RetroArcadeRacer) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A pseudo-3D arcade racer in the style of OutRun: a road that bends into the distance, hills, striped curbs and lap times, all drawn with simple perspective math. |
| [Shadow of the Beast](vbpge/games/SotB) | 201 | Windows, Linux, macOS, WebAssembly, Android | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A parallax scrolling demo in the style of the Amiga game Shadow of the Beast: layers of clouds, mountains, grass, trees and a fence scroll at different speeds while a runner and a bat animate, with the title music playing. |

### graphics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [10 PRINT](vbpge/graphics/10print) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The classic one-line BASIC maze, `10 PRINT CHR$(205.5+RND(1));:GOTO 10`, drawn as random diagonal line segments that fill the screen and then scroll upward. |
| [1500 Circles](vbpge/graphics/1500_Circles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A spirograph-like pattern built from 1,500 circles, added one per frame in a repeating cycle of colors. |
| [8 Bits Of Image Processing](vbpge/olc/graphics/8BitsImProc) | 301 | Windows only | [OpenCvSharp4.Windows](https://www.nuget.org/packages/OpenCvSharp4.Windows), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Eight classic image-processing algorithms running on live webcam video, drawn side by side with the input. |
| [Alpha Sparkles](vbpge/graphics/AlphaSparkles) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Hold the mouse button to spray translucent white and grey rays that build up into a glowing starburst. |
| [Amiga Ball](vbpge/graphics/AmigaBall) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A red and white checkered ball in the style of the famous Amiga demo, drawn pixel by pixel on a grey background with the colors cycling to make it look like it spins. |
| [Amiga Demo by Laxity](vbpge/graphics/AmigaDemoLaxity) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An animated line curve in orange and cyan, drawn twice (normal and flipped) and slowly morphing as its parameters change. |
| [Animated Sinewave](vbpge/graphics/AnimWave) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of dots that forms a skewed three-dimensional surface and ripples like a wave. |
| [Archimedes Spiral](vbpge/graphics/ArchSpiral) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A single spiral drawn pixel by pixel from the polar equation of an Archimedean spiral. |
| [Art Circles](vbpge/graphics/ArtCircles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A symmetrical arrangement of large overlapping circles on a colored background, drawn once with a custom pixel mode. |
| [Art Circles 2](vbpge/graphics/ArtCircles2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rings of overlapping circles whose count changes every few seconds, with overlapping areas flipped in color to create an interference pattern. |
| [Atlantis](vbpge/graphics/Atlantis) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flowing, swirling spiral line that wobbles like a wave, drawn translucently so the strands glow where they overlap. |
| [Bam Cymbal](vbpge/graphics/BamCymbal) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Circles of random size pulse out from the center in blue, drawn so fast that they pile up into a shimmering, cymbal-like disc. |
| [Banthorpe Plot](vbpge/graphics/BanthorpePlot) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A three-dimensional-looking surface plot with rippling terrain, redrawn as a parameter changes. |
| [Batoidea](vbpge/graphics/Batoidea) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flapping, ray-like shape made of vertical lines in a blue-to-yellow gradient, rippling like the wings of a manta ray. |
| [Boing Ball](vbpge/graphics/BoingBall) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The red and white checkered bouncing ball in the style of the Amiga demo, spinning above a purple grid with a grey shadow. |
| [Bouncing Balls 3](vbpge/graphics/Balls3) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Twenty green circles bounce around the window and reverse direction when they hit the edges. |
| [Boxes](vbpge/graphics/Boxes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rows of wireframe boxes in green, yellow and cyan, drawn with simple perspective and swaying from side to side. |
| [Bubble Universe](vbpge/graphics/BubbleUniverse) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A swirling cloud of dots drawn by iterating a pair of sine and cosine equations 40,000 times per frame, the "Bubble Universe" effect. |
| [Colorful Waves](vbpge/graphics/Waves) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A 3D chart of a rippling surface drawn as colored contour lines, in the style of QBasic's SCREEN 12. |
| [Commodore PET Hat](vbpge/graphics/CPET_Hat) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A wire-frame hat in green on black, drawn point by point in the style of the old Commodore PET, with a caption on top. |
| [Dotty Contours](vbpge/graphics/DottyContours) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of small dots whose positions and sizes are pushed around by a drifting noise field, so they flow like contour lines. |
| [Explode](vbpge/graphics/Explode) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand dots burst out from the center of the screen and then fall under gravity. |
| [Fake Copper](vbpge/graphics/FakeCopper) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Horizontal shaded bars that wave up and down in front of a scrolling starfield, imitating the "copper bar" effect of the Amiga. |
| [Fake Voronoi Plasma](vbpge/graphics/FakeVoronoiPlasma) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A shifting, colorful plasma made of translucent squares, with a faint Voronoi-like look. |
| [Fedora](vbpge/graphics/Fedora) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A fedora hat that draws itself slowly, one point per frame, in yellow and grey. |
| [Fireworks](vbpge/graphics/Fireworks) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rockets climb the screen, burst into fragments and then into fading stars, with gravity pulling everything down. |
| [Flippy Hex Maze](vbpge/graphics/FlippyHexMaze) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A hexagonal grid of three-armed cells whose arms rotate smoothly, so the maze appears to flip over and over. |
| [Flippy Hex Maze (Second Version)](vbpge/graphics/FlippyHexMaze2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A second take on the flipping hex maze: each cell randomly turns a third of a turn and settles into a new orientation. |
| [Game of Life](vbpge/olc/graphics/GameOfLife) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Conway's Game of Life on a 160 by 100 grid, started from a random scatter of live cells. |
| [Gears](vbpge/graphics/Gears) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Seven colored gears of different sizes whose teeth ripple as they turn. |
| [Hyperspace](vbpge/graphics/Hyperspace) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flight through a tunnel of colored streaks rushing toward you, made by cycling the palette instead of redrawing. |
| [Isometric Tiles](vbpge/olc/graphics/IsometricTiles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small isometric world: click a tile to cycle it through a visible tile, trees, a beach and water, with the tile under the mouse picked correctly. |
| [Loxodrome](vbpge/graphics/Loxodrome) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A spiral line wrapped around a sphere, seen in 3D, drawn in green. |
| [Mathematical Patterns](vbpge/graphics/AniMathPat) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Morphing scatter plots: a formula generates a cloud of 15,000 points, and the picture slides smoothly from one random pattern to the next. |
| [Mazes](vbpge/olc/graphics/Mazes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A maze that builds itself on screen, one step at a time, using a depth-first search with a stack that backtracks when it gets stuck. |
| [Palette Boxes](vbpge/graphics/6502_Boxes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A square outline made of four lines that sweeps inward, with each pass stepping the color of the pixels it crosses through a palette. |
| [Path Finding A*](vbpge/olc/graphics/PathFinding_AStar) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draw walls with the mouse and watch the A* algorithm find the shortest path between a start and an end node on a 16 by 16 grid. |
| [Path Finding Wave Propagation](vbpge/olc/graphics/PathFinding_WaveProp) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flood-fill wave spreads out from a target on a grid, and the resulting distances are turned into a flow field of arrows that point the way around obstacles. |
| [Polygon Collisions 1](vbpge/olc/graphics/PolygonCollisions1) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Three convex polygons you can push around, with four different overlap tests you can switch between. |
| [Polygons](vbpge/graphics/4501_Polys) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A web of regular polygons, from triangles up to 19-sided shapes, drawn with every corner joined to every other corner. |
| [Random Area Filling](vbpge/graphics/AreaFill) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Randomly placed colored discs or squares that only land where there is empty space, so the screen slowly packs itself full. |
| [S Virjee Fractal](vbpge/graphics/SVirjeeFractal) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A zooming, shifting fractal rendered pixel by pixel, in blues, whites and the occasional hot color. |
| [Shadow Casting 2D](vbpge/olc/graphics/ShadowCasting2D) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Line of sight in 2D: a light follows the mouse in a room of blocks, and only the area the light can reach is lit. |
| [Shapes](vbpge/graphics/Shapes) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Random colorful polygons and stars pile up on the screen until it is cleared and the process starts again. |
| [Snow Balls](vbpge/graphics/SnowBalls) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand snowflakes drift down a dark window, blown about by wind that changes direction every few seconds. |
| [Spiral](vbpge/graphics/Spiral) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Two thousand green dots form a looping, braided curve that slowly shifts, like a classic oscilloscope figure. |
| [Spirograph](vbpge/graphics/Spirograph) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A ring of short lines that turn around a circle, making a spirograph pattern in green. |
| [Spirographs](vbpge/olc/graphics/Spirographs) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws spirograph curves with a pen carried by a small gear rolling inside a large one, with sliders to change the gears. |
| [Sprite Transforms](vbpge/olc/graphics/SpriteTransforms) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A car sprite, rotated and positioned with a 2D affine transform and drawn with transparency. |
| [Webcam](vbpge/olc/graphics/Webcam) | 201 | Windows only | [OpenCvSharp4](https://www.nuget.org/packages/OpenCvSharp4), [OpenCvSharp4.runtime.win](https://www.nuget.org/packages/OpenCvSharp4.runtime.win), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Shows the live picture from a webcam in the pixel window, one pixel at a time. |
| [Xmas Tree](vbpge/graphics/XmasTree) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A rotating Christmas tree made of green dots, with a yellow star-like curve in front of it. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Empty](vbpge/olc/learning/Empty) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The smallest [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) program: a window with a blank pixel screen and the two methods every program overrides, ready to be filled in. |
| [Hello World](vbpge/olc/learning/HelloWorld) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first tour of the pixel engine: random noise, colored squares, a square you move with the arrow keys, and a mouse cursor, switched with the space bar. |
| [Polymorphism](vbpge/olc/learning/Polymorphism) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small drawing editor where lines, boxes, circles and curves are all handled through one abstract `Shape` class, with a pannable, zoomable grid. |

### math

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Lissajous Curves](vbpge/math/LissajousCurves) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of twelve Lissajous curves, each drawn in a different QBasic color. |
| [Plinko](vbpge/math/Plinko) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A Plinko board simulation: 5,000 dots stream across the screen, and at regular steps each one moves randomly up or down, so the crowd spreads out into a bell shape. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [NES Emulator Part 2: The CPU](vbpge/olc/tools/NESp2) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The 6502 processor at the heart of the NES, emulated in Visual Basic and shown in a debugger-style window that steps through a small hand-assembled program. |
| [NES Emulator Part 3: Buses, RAMs, ROMs and Mappers](vbpge/olc/tools/NESp3) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The NES emulator after it gets a system bus, cartridge loading and a first stub of the picture processor, which for now only draws random noise. |
| [NES Emulator Part 4: PPU Background Rendering](vbpge/olc/tools/NESp4) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The NES emulator now draws backgrounds: the picture processor reads the pattern and name tables and the palettes, so a cartridge's screen appears, and the controller keys work. |

## winforms

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Game Loop](winforms/games/GameLoop) | 301 | Windows only |  | A drawing benchmark in a Windows Forms game loop: each frame it clears a double-buffered surface, draws 1,400 random shapes and shows how many frames per second it managed. |
| [Typing Invaders](winforms/games/TypingInvaders) | 201 | Windows only |  | Letters fall down the window and you shoot them by pressing the matching key. |

## x16

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Shapes](x16/Shapes) | 101 | Commander X16 |  | Draws rings, diagonals, a frame and a row of color swatches on the Commander X16's 320 by 240 screen. |

---

*This file is generated from the samples by `ci-tools/Indexer`: do not edit it by hand.*
