INCLUDE ../DialogueTestFuncs.ink

#speaker: Veteran #portrait: shadow
~FadeInCharacter(1)
Hey... #speaker: Veteran #portrait: shadow
*   Good to see you again!
        -> intro
*   Oh, hey.
        -> intro
*   ...
        -> intro

=== intro === 
You going to help me out?. #speaker: Veteran #portrait: normal
*   Yeah, I got you. One sec. (Sell)
        -> sell
        
*   Maybe...maybe. Let me ask you a question first. (Question)
        ->questions
        
*   Hell no, get out of here. # speaker: Player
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

* How's retirement?
    ->retirement
    
* Do you have any family?
    ->family

+ [I'm done asking questions]
->request

==job==
I'm retired now, but I used to work for the police.
->questions

==age==
I'm 47 years old. Probably one of the oldest people around here strange enough.
->questions

==politics==
They're nice enough, at the very least they helped me put food on the table.

Can't say I particularly see eye to eye with them and the rest of their employees anymore
->questions

==retirement==
Boring. I have nothing to do. My routine is gone...comepletely. It's why I've started to look for some new hobbies. Otherwise I think I might go crazy.
    ->questions
    
==family==
Not anymore.
    ->questions

=== ending == 
- ~FadeOutCharacter(1)
~Wait(0.4)
-> END