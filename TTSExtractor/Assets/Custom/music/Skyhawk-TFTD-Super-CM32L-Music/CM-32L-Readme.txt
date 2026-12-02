2023-04-07
Version 3.0 - MASSIVE UPDATE!
Renamed mod as Super-CM-32L Musics

Due to the dynamic range of these compositions, some songs are *much* quieter than others, which is not ideal in OpenXCom.
I have performed semi-normalization on these, so loudness differences remain but no songs should be "too quiet".

Terror From The Deep MT-32 MIDI played through MUNT emulating a Super-CM-32L

This is arguably less authentic than an actual MT-32 hardware recording, but in every single way that authenticity is harmed actual sound quality is MASSIVELY improved.

There is zero analog noise, meaning a much better Signal-to-Noise ratio than actual hardware recordings - especially given all the hardware compromises that Roland made to drive down the cost of these units.

Lastly, these compositions appear to give no care at all to the actual polyphony capability of the synthesizer.
  - Several tunes exceed the capability of the actual hardware. GMINTER3 has an entire new instrument that doesn't play on the MT-32 at all.
  - MUNT is able to emulate a super-instrument that does not have those limits, allowing it to render *all* the notes that the composition requests.

Some looping pieces may exhibit a very slight glitch every second loop unless your OpenXCom build has SDL_Mixer2 and it's LOOPSTART support.

*** Installation

This is a Nightly-compatible package.

  - You don't even need to unpack this for OpenXCom Extended - just drop the zip into your mods directory
  - Otherwise, simply extract this archive into your mods directory

Enable the mod from the Mods menu when you start OpenXCom. You may need to set Music Format to Ogg in Options -> Audio.
---------------

2021-05-21
Version 2.0

THIS REQUIRES AN OPENXCOM BUILD WITH SDL_Mixer2. AT TIME OF WRITING THIS IS ONLY THE EXPERIMENTAL ANDROID AND iOS BUILDS.
IF YOUR BUILD DOES NOT HAVE THIS, TRACKS WITH OVERLAPPING REVERB WILL SOUND SLIGHTLY BROKEN ONCE EVERY 2 LOOPS.

2019-10-23
Revision 3 repacked as a Nightly-compatible mod. Just drop the folder into your mod directory and enable the mod on the main menu.
-----------------------------------

This is revision 2 of my OpenXCom TFTD MT-32 music pack.

The reference music files for TFTD do not include GMWIN and GMLOSE. This is the music for the Victory and Game Over slideshows. Should this naming convention change a new revision will be necessary.

This revision was re-cut from the original MT-32 captures to a 44.1kHz final audio rate, to address issues with 48kHz audio in OpenXCom.

---------------
Install like any other OpenXCom Music Pack:

Extract the contents into <datadirect>/SOUND, overwriting as necessary.

In Game Options -> Audio, make the following changes:
set Music Format to OGG, or else make sure there are no other GM*.* files in the directory.
Set Audio Sample Rate to 44.1 KHz
---------------

Further details might be available at:
http://openxcom.org/forum/index.php?topic=2330.0
