using System.Collections;
using UnityEngine;

// K saves the frame as it is, with a caption under it, as a PNG the browser downloads.
public class PhotoCapture : Singleton<PhotoCapture>
{
    private bool taking;

    private void Update()
    {
        if (!taking && Input.GetKeyDown(KeyCode.K))
        {
            StartCoroutine(Take());
        }
    }

    private IEnumerator Take()
    {
        taking = true;

        // The screen is only readable once the frame, UI and post pass included, is drawn.
        yield return new WaitForEndOfFrame();

        var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        try
        {
            shot.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
            shot.Apply(false);
            PageReady.Photo(shot.EncodeToPNG(), PhotoCaption.For(Places.ForRun()?.Name, SaveStore.Data.Visits));

            // Otherwise the only sign is a download the browser may keep quiet about.
            ToastManager.GetInstance().Show("PHOTO SAVED");
        }
        finally
        {
            Destroy(shot);
            taking = false;
        }
    }
}
