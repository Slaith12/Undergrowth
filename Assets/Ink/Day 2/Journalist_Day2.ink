INCLUDE ../DialogueTestFuncs.ink


#speaker: Journalist #portrait: shadow
~FadeInCharacter(1)
Hello hello! #speaker: Journalist #portrait: shadow
*   Still looking for a scoop?
        -> intro
*   Guess you won't be leaving me alone anytime soon?
        -> intro

=== intro === 
Well aren't you smart! You're right on the money, so what do you say you hook me up? #speaker: Journalist #portrait: normal
*   Here you go. (Sell)
        -> sell
*   Yeah, and what exactly are you looking for this time? (Question)
        ->questions
        
*   Leave me alone you weirdo. (Refuse) # speaker: Player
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

* What news do you even work for?
    ->news_station

+ [I'm done asking questions.]
->request

==job==
...Seriously? You might not be a detective or anything, but you can't take a wild guess? 
->questions

==age==
I'm 36, now less talky more showy please and thank you.
->questions

==politics==
They are the absolute worst, but it'll make for a good story when someone finally pushes them out so I'm not gonna complain too much I suppose.
->questions

== news_station ==
I don't! I am an in-de-pend-ent reporter. So I'm my own boss, and I get to look into whatever I find most interesting. I don't have a way of spreading the news I gather super easily, but there are some people that pay to know things so I do well enough.
    ->questions
    

=== ending == 
- ~FadeOutCharacter(1)
~Wait(0.4)
-> END