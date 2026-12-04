INCLUDE ../DialogueTestFuncs.ink


#speaker: Prepper #portrait: shadow
~FadeInCharacter(1)
Pssssst. #speaker: Prepper #portrait: shadow
*   Hello again.
        -> intro_question 
*   Oh, hello!
        -> intro_question 
*   You again?
        -> intro_question 

=== intro === 
Yeah, hi. Look I need more than what you gave me last time. #speaker: Prepper #portrait: normal
*   Straight to the point this time, huh?
        -> point
*   Well maybe I don't have anything for you this time. # speaker: Player
        -> nothing

=== point ===
Yeah. I just need to get setup so I don't have to keep coming back into town if at all possible. #speaker: Prepper # portrait: normal
*   Alright, here you go. (Sell) # speaker: Player
        -> sell
*   One sec. (Ask questions)  # speaker: Player 
        -> questions
*   Not this time, sorry (Refuse) # speaker: Player 
        -> refuse

=== nothing ===
What's your deal? Just sell to me and I'll be on my way. # speaker: Prepper # portrait: normal
*   Fine. # speaker: Player 
        -> sell
*   Let me ask you something first. # speaker: Player
        -> questions
*   I'll choose who I want to sell to, now get out of here. # speaker: Player 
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

+ [I'm done asking questions.]
->request

==job==
I don't have a job, I try to stay out of the city as much as possible. Most days I just spend in my bunker.
->questions

==age==
I'm 25.
->questions

==politics==
I don't trust them at all. There is something up with them, so the less time I'm here the better.
->questions
    

=== ending == 
- ~FadeOutCharacter(1)
~Wait(0.4)
-> END