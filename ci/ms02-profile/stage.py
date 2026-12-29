"""Wire the synthetic device only into the disposable Linux checkout."""
from pathlib import Path
import shutil
scripts=Path('GrowingStreetUnity/Assets/Scripts')
shutil.copy('ci/ms02-profile/ProfileProof.cs',scripts/'ProfileProof.cs')
def patch(path,pairs):
    file=scripts/path
    data=file.read_text()
    for old,new in pairs:
        if data.count(old)!=1: raise ValueError('Review test injection: '+old)
        data=data.replace(old,new)
    file.write_text(data)

patch('GardenGame.cs',[
    ('            LoadAdventure();','''            LoadAdventure();
            Application.runInBackground=true;
            StartCoroutine(ProfileProof());'''),
    ('if(driveTest) move=testStick;', '''if(driveTest && inspect==Inspection.StairRun)
            {
                PrepareThumb();
                ReadInput();
            }
            else if(driveTest) move=testStick;'''),
    ('for (int i = 0; i < Input.touchCount; i++)\n            {\n                Touch finger = Input.GetTouch(i);',
     '''bool device=driveTest && inspect==Inspection.StairRun;
            for (int i = 0; i < (device?1:Input.touchCount); i++)
            {
                Touch finger = device?thumb:Input.GetTouch(i);''')])
patch('StreetInspection.cs',[
    ('Time.captureDeltaTime=previousDelta;\n            driveTest=true;', 'Time.captureDeltaTime=.05f;\n            driveTest=true;'),
    ('for(int pass=0;pass<2;pass++)','for(int pass=0;pass<4;pass++)'),
    ('float sign=pass==0?1:-1;', 'float sign=pass%2==0?1:-1;'),
    ('(pass==0?Bedroom.Origin.y:Bedroom.Upstairs.y)','(pass%2==0?Bedroom.Origin.y:Bedroom.Upstairs.y)'),
    ('t<.55f && n<samples.Length','t<1.48f && n<samples.Length')])

# The proof advances the real lesson clock explicitly between taps. Keep the
# short cleaning introduction so the full-review control is exercised too.
patch('StoryLessons.cs',[
    ('if(capturePending) brief=false;', 'if(capturePending) brief=inspect==Inspection.CleaningDemo;'),
    ('if(capturePending) continue;', 'if(!string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("CAPTURE_DIR"))) continue;')])

# Only in this disposable player, select a real carried piece per fixture and
# let the pointer probe operate the post-cover lesson instead of skipping it.
patch('StreetInspection.cs',[
    ('carried=task==TaskId.Sort?1:-1','carried=task==TaskId.Sort?inspectStep-1:-1'),
    ('demonstration.Tick(20);\n                        LessonInput(1);','// ProfileProof drives each of the three water steps.'),
    ('Time.captureDeltaTime=1f/60;', 'Time.captureDeltaTime=inspect==Inspection.FigPractice?1f/30:1f/60;')])

# Simulate the four legal collection checkpoints in separate player processes.
patch('StreetInspection.cs',[
    ('if(inspect==Inspection.PendingReview) seed.pendingReview=seed.delivered=1;',
    '''if(inspect==Inspection.DisposalCards)
            {
                seed.delivered=inspectStep-1;
                seed.seen=(1<<seed.delivered)-1;
            }
            if(inspect==Inspection.PendingReview) seed.pendingReview=seed.delivered=1;''')])
