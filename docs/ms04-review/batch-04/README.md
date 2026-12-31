# MS-04 · Day 1 · batch 4

[Draft PR 4](https://github.com/mqindil/G1/pull/4) · [Unity CI](https://github.com/mqindil/G1/actions/runs/53002983057) · [.NET checks](https://github.com/mqindil/G1/actions/runs/53002983041) · [Camera and lighting log](capture-settings.txt) · [Dialogue sheet](lines.csv)

## Before and after

The 1280 × 720 PNGs come directly from the [Linux player build](https://github.com/mqindil/G1/commit/d28b3ecbbb8da3c027d5f0aa6d20387332921631). Each pair uses the same camera pose, field of view, lighting preset and frame. The two gameplay shots on the left reproduce [approved batch 3](../batch-03/README.md) byte for byte. The test imports its action from 4d643b1b into a disposable checkout. Both sides use the normal third-person camera at 57° and sample step 23 at 30 Hz.

The next five rows compare the same test scene with the new activities and props disabled and enabled. They are staged comparisons in the same executable. The crop row images show the final growth state. The CI fixture jumps between activities, so these stills cannot establish a continuous playthrough.

The two full map pairs compare the original and optimized overhead view at the same zoom. The landmarks and pins stay in place, with fewer fine details and shadow passes. The [previous measurement](https://github.com/mqindil/G1/actions/runs/53000573210) reached 267 draw calls and 466,841 triangles. These samples now use 142 and 176,906. The change only applies to the live orthographic map.

| View | Before | After |
| --- | --- | --- |
| Dig · normal game camera | ![Before DigPlay](Before-DigPlay1280.png) | ![After DigPlay](DigPlay1280.png) |
| Cover · normal game camera | ![Before CoverPlay](Before-CoverPlay1280.png) | ![After CoverPlay](CoverPlay1280.png) |
| C01 · leaking hose and blocked drain | ![Before Drain](Before-Drain1280.png) | ![After Drain](Drain1280.png) |
| C02 · planting order | ![Before Order](Before-Order1280.png) | ![After Order](Order1280.png) |
| C02 · seed selection | ![Before Sow](Before-Sow1280.png) | ![After Sow](Sow1280.png) |
| C02 · watering decision | ![Before WaterMeter](Before-WaterMeter1280.png) | ![After WaterMeter](WaterMeter1280.png) |
| C02 · two crop rows at full growth | ![Before Rows](Before-Rows1280.png) | ![After Rows](Rows1280.png) |
| Full map · Arabic | ![Before ArRoute](Before-ArRoute1280.png) | ![After ArRoute](ArRoute1280.png) |
| Full map · English | ![Before EnRoute](Before-EnRoute1280.png) | ![After EnRoute](EnRoute1280.png) |

[Excess water and drain action](Overflow1280.png)

## Review notes

- The scoop launches twelve uneven clods from the existing pool. A soft dust quad expands behind the throw and disappears after roughly half a second. Its tint is warmer than the background without turning the soil white.
- New profiles sort five dry items. Existing saves keep their six-item route. The drain choice guides children to involve Grandpa. The valve closes and the trapped leaves clear during the existing adult action. The Green Key is derived from the saved checkpoint. The next kit interaction includes the Saeed and Omar exchange.
- C02 adds a four-step planting puzzle, two seed choices and a moisture preview. Extra water requires drainage before a correct stop. Only the successful action commits watering. The two rows grow at different rates in the weeks sequence.
- CI checked both pickup counts through serialization, the wrong answer and retry at the drain, planting order, both seed selections, overflow recovery, and audio routing for both languages. The wall, veranda and both Teta shots were checked against the approved images.
- These are incremental Day 1 activities. The dialogue panels still need full cinematic staging. The moisture challenge currently demonstrates excess water through the meter and recovery choice. A wilt animation and the complete grade 1 and grade 6 end-to-end reviews are outstanding.

## Measured render cost

[Day 1 samples](APX-Day.csv) · [36 lighting samples](APX.csv)

The separate Unity development player records render counters. Each activity row is a sample, not a device frame-rate measurement. Budget limits are 150 draw calls and 220,000 triangles.

| View | Draw calls | Triangles |
| --- | ---: | ---: |
| DigPlay | 86 | 121,999 |
| CoverPlay | 99 | 123,973 |
| Drain | 94 | 114,328 |
| Order | 24 | 52,105 |
| Sow | 23 | 53,027 |
| WaterMeter | 27 | 53,325 |
| Rows | 28 | 54,985 |
| ArRoute | 142 | 176,906 |
| EnRoute | 142 | 176,906 |
| Overflow | 27 | 53,303 |
| L-DYN | 37–82 | 87,596–126,434 |
| L-BAKE | 34–78 | 79,312–125,550 |
| L-MIX | 37–80 | 87,596–126,370 |

## Voice production is awaiting the owner's choice

The [line sheet](lines.csv) maps 56 stable dialogue IDs to Egyptian Arabic and English text. Each ID has separate ar and en files. The 112 current Ogg files contain the same short synthetic paper noise for playback testing. No recorded speech is bundled. The game skips these markers. A ready clip takes priority, followed by the Android reader for that language if needed. A sound cue and the caption remain if no voice is available. Grades 1–2 request automatic playback and grades 1–6 can replay a prompt.

Free production options

1. **Phone recording.** Use the phone's recorder or [Fossify Voice Recorder](https://f-droid.org/packages/org.fossify.voicerecorder/) with a native Egyptian speaker and an English speaker. This is the recommended route for natural local delivery.
2. **Volunteer cast.** Record short takes for each character with permission to distribute their work in the game and the public repository. Use [Audacity](https://www.audacityteam.org/) for free offline trimming and cleanup when a computer is available.

[Microsoft lists an F0 quota](https://azure.microsoft.com/en-us/pricing/details/speech/) and [Egyptian Arabic voices](https://learn.microsoft.com/en-us/azure/ai-services/speech-service/language-support?tabs=tts). Its [TTS output terms](https://www.microsoft.com/licensing/terms/en-US/product/MicrosoftAzure/all) restrict the prebuilt neural voice output grant to paid-tier customers. This batch excludes Azure audio. No cloud account, key or paid service is required.

### Importing authorized takes later

Keep original takes outside the public checkout. Supply one cleared WAV per ID under `ar/` or `en/` in a private input folder. Use a WAV export for recordings made in other formats. [The packer](../../../GrowingStreetUnity/ArtSource/voice.py) requires Python 3 and local FFmpeg for encoding. It trims metadata, converts to mono 24 kHz Vorbis and marks only the provided language ready. Existing Unity GUIDs remain stable.

```sh
python3 GrowingStreetUnity/ArtSource/voice.py --takes /path/to/cleared-wav
python3 GrowingStreetUnity/ArtSource/voice.py
```

The Linux smoke test enables one marker per language in memory and verifies routing, sample rate, mono import and cancellation. Separate local tests used a temporary test WAV to verify Arabic-only replacement and rejection of an unknown ID. No voice provider was selected. Pronunciation, intelligibility and synchronization require listening to actual takes on Android.

PR 4 stays open. MS-04 requires the owner's phone test report and review before closure.
