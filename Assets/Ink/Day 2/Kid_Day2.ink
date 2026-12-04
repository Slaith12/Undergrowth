INCLUDE ../DialogueTestFuncs.ink


#speaker: Kid #portrait: shadow
~FadeInCharacter(1)
psssssst... hey, it's me! #speaker: Kid #portrait: shadow
*   Coming back so soon?
        -> intro
*   You shouldn't be here.
        -> intro

=== intro === 
Well, you're the only person in the city with this kinda stuff so I figured, y'know. Might as well! #speaker: Kid #portrait: normal
*   Well if you're coming all this way, how can I say no to that? (Sell)
        -> sell
*   Yeah, that makes sense. What have you been up to? (Question)
        -> wellbeing
        
*   You should get out of here. (Refuse) # speaker: Player
        -> refuse

== wellbeing ==
I haven't really been up to much to be honest, why is there something you wanted to know?
    ->questions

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

* How's the girlfriend?
    ->girlfriend

+ [I'm done asking questions]
->request

==job==
My parents are getting pretty old, so I just help them out where ever I can. I don't really have a job though. #speaker: Kid
->questions

==age==
I'm 20. I was born in my parents bunker around the time this city started really picking up. #speaker: Kid
->questions

==politics==
I don't know? I don't really have an opinions on that kinda stuff I guess. They seem alright. #speaker: Kid
->questions
    
==girlfriend==
Good! We're making plans to do something with my parents soon. It'll be nice to get out I think.
    ->questions


=== ending == 
- ~FadeOutCharacter(1)
~Wait(0.4)
-> END