INCLUDE ../DialogueTestFuncs.ink


#speaker: Biologist #portrait: shadow
~FadeInCharacter(1)
HELLO AGAIN!! #speaker: Biologist #portrait: shadow
*   Hi!
        -> intro
*   Jeez, a little loud there.
        -> intro
*   Would you please not speak so loud?
        -> intro

=== intro === 
Sorry, guess I should be a little quieter huh? Anyways, how are you!?. #speaker: Biologist #portrait: normal
*   I'm doing good, same as last time?
        -> same
*   I'm doing good, what's going on with you? (Question)
        ->questions
        
*   I'd be better if you left. # speaker: Player
        -> leave

=== same ===
Yes please! Anything will do. #speaker: Biologist # portrait: normal
*   This work for you? (Sell) # speaker: Player
        -> sell
*   One sec. (Ask questions)  # speaker: Player 
        -> questions
*   I don't have anything for you this time, sorry. (Refuse) # speaker: Player 
        -> refuse

=== leave ===
Awww. I'm sorry, I don't know what I did but I can leave. # speaker: Biologist # portrait: normal
        -> refuse


==request==
+ [(Sell Plant)]
    ->sell
+ [(Keep Questioning)]
    ->questions
+ [(Refuse Service)]
    ->refuse    
    
=== refuse === 
    ~refuse_service()
    -> ending
=== sell === 
    ~sell_plant()
    -> ending
    
    ==questions==
* [What do you do for a living?]
->job

* [How old are you?]
->age

* [What do you think of the family that runs the city?]
->politics

* [What kind of plants are you looking for?]
->plants

* How's your research going?
    ->research

+ [I'm done asking questions.]
->request

==job==
The bunker I grew up in was filled with all kinds of books on life before things went the way they did. I've started using them to do some research on how plants and animals are now. # speaker: Biologist

I'm hoping that I can bring things back to how they used to be. My Grandma has always loved some of the pictures in our books.
->questions

==age==
I'm 28, guess I'm starting to get kinda old huh? # speaker: Biologist
->questions

==politics==
I don't like some of their rules, it makes my research more difficult.  # speaker: Biologist
->questions

==plants==
Honestly, I will take anything. Finding living plants outside is next to impossible, so I'll need whatever I can get to jumpstart my research. # speaker: Biologist
->questions

== research ==
Not great to be honest. There just aren't enough living things out there for me to really study. Plants are one thing, but try finding animals out there. It's not been going too great. If I don't make some progress soon I might just have to find some real work so I'm at the very least able to support myself.
    ->questions
    
    

=== ending == 
- ~FadeOutCharacter(1)
~Wait(0.4)
-> END