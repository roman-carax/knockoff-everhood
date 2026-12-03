I tried to make a small version of Everhood for a final project during high school.

Most of it isn't too notable, but I did make two things that I keep in case I need in the future.

The first is a sort of ugly text generator, that generates the sentences letter by letter. Each letter is paired by a short mp4 soundbyte taken from a longer bunch of sounds to give the illusion of speaking/tone for the purposes of character differentiation. I'm not really sure what that technique is called, but that's what it is (soundfront? voice grunting?)

The second is a semi-functional MIDI file to four-lane rhythm game obstacle spawner. Basically, it finds every note in the MIDI file, finds four ranges of pitches that when sorted into buckets have equal sizes. These buckets are the lanes. When a note comes up in the MIDI file in one of these buckets, the game spawns an obstacle that flies down that lane towards the player. I say semi-functional, because it has a small issue that it in order for the game to be playable, it has a set limit on obstacle spawns in each lane to prevent a bunch of the same note showing up as a giant glowing line in the lane. Also, it has a delay, but that's because the lanes spawn point for obstacles is far. 
