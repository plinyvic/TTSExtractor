2023-04-07
Version 3.1
Corrected Amplification/Normalization of audio

Due to the dynamic range of these compositions, some songs were *much* quieter than others, which is not ideal in OpenXCom.
Some songs remain quieter than others, just not *as* quiet as they were.

---------------

2023-04-02
Version 3.0 - MASSIVE UPDATE!
Renamed mod as Super-CM-32L Musics

UFO Defense MT-32 MIDI played through MUNT emulating a Super-CM-32L

This is arguably less authentic than an actual MT-32 hardware recording, but in every single way that authenticity is harmed actual sound quality is MASSIVELY improved.

There is zero analog noise, meaning a much better Signal-to-Noise ratio than actual hardware recordings - especially given all the hardware compromises that Roland made to drive down the cost of these units.

Additionally, this soundtrack makes use of CM-32L sounds that the MT-32 does not have.
  - Police siren and gunshots during the introduction
  - Heartbeat during Battlescape

Lastly, these compositions appear to give no care at all to the actual polyphony capability of the synthesizer.
  - Several spots in the introduction and a bit of GMGEO2 are actually dropping notes because the hardware doesn't have enough resources to render all the notes requested. This is super obvious in the introduction.
  - MUNT is able to emulate a super-instrument that does not have those limits, allowing it to render *all* the notes that the composition requests.

Some looping pieces may exhibit a very slight glitch every second loop unless your OpenXCom build has SDL_Mixer2 and it's LOOPSTART support.

The Cydonia briefing differs significantly from the General MIDI version of the same song, and sounds much more bare.

*** Installation

This is a Nightly-compatible package.

  - You don't even need to unpack this for OpenXCom Extended - just drop the zip into your mods directory
  - Otherwise, simply extract this archive into your mods directory

Enable the mod from the Mods menu when you start OpenXCom. You may need to set Music Format to Ogg in Options -> Audio.
---------------

2023-03-27
Version 2.2 - corrected naming mistake on archive file
OXCE should be able to work with just the .7z in the mods folder, no need to even unpack it.
---------------


2021-05-25
Version 2.0

This was captured with the MT-32 Reverb control set to 5/10. (The default power-on configuration)

THIS REQUIRES AN OPENXCOM BUILD WITH SDL_Mixer2. AT TIME OF WRITING THIS IS ONLY THE EXPERIMENTAL ANDROID AND iOS BUILDS.
IF YOUR BUILD DOES NOT HAVE THIS, TRACKS WITH OVERLAPPING REVERB WILL SOUND SLIGHTLY BROKEN ONCE EVERY 2 LOOPS.


2019-10-23
Revision 3 repacked as a Nightly-compatible mod. Just drop the folder into your mod directory and enable the mod on the main menu.
---------------


This is revision 3 of my OpenXCom Enemy Unknown MT-32 music pack.

Unless the developers give me a way to offset-loop music in the future, I do not expect there to be any future releases. Yes, that's what I said for revision 2.

Due to popular demand and apparent issues with 48KHz Playback in OpenXCOM that I haven't personally encountered, this release has been down-sampled to 44.1 kHz. As I no longer have the original Audacity cuts used to generate this release, this has been downsampled from the .ogg versions of revision 2.

There are three caveats:
1) Due to how it loops, the first second or so of the Interception music sounds a little lousy (reverb from just before the looping point).
2) The Cydonia briefing differs significantly from the General MIDI version of the same song, and sounds much more bare.
3) There is a police siren present during the opening sequence as played on a CM-32L or LAPC-I, that is not present on the MT-32.

---------------
Install like any other OpenXCom Music Pack:

Extract the contents into <datadirect>/SOUND, overwriting as necessary.

In Game Options -> Audio, make the following changes:
set Music Format to OGG, or else make sure there are no other GM*.* files in the directory.
Set Audio Sample Rate to 44.1 KHz
---------------

Further details might be available at:
http://openxcom.org/forum/index.php?topic=2270.0
