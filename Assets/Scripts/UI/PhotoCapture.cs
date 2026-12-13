using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        // A toast from an earlier photo mustn't be in this one.
        ToastManager.GetInstance().Clear();

        // The screen is only readable once the frame, UI and post pass included, is drawn.
        yield return new WaitForEndOfFrame();

        var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        try
        {
            shot.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
            shot.Apply(false);
            // The title belongs to no place, though the last run's mode outlives it.
            var onTitle = SceneManager.GetActiveScene().name == PauseMenu.TitleScene;
            PageReady.Photo(shot.EncodeToPNG(), PhotoCaption.For(onTitle ? null : Places.ForRun()?.Name, SaveStore.Data.Visits));

            // A download alone may go unnoticed. Not paused: its clock stops, so it would never fade.
            if (Time.timeScale > 0f)
            {
                ToastManager.GetInstance().Show("PHOTO SAVED");
            }
        }
        finally
        {
            Destroy(shot);
            taking = false;
        }
    }
}
