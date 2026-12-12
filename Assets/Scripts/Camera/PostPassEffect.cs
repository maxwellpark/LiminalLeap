using UnityEngine;

// On a camera, draws the post pass over what it rendered. The mirror's camera gets the grade
// without the bloom, which would cost a full-size blur for a small picture.
[RequireComponent(typeof(Camera))]
public class PostPassEffect : MonoBehaviour
{
    private const int Prefilter = 0, Blur = 1, Composite = 2, GradeOnly = 3;

    private Material material;
    private Camera view;

    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }

    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        material ??= PostPass.MakeMaterial();
        view ??= GetComponent<Camera>();
        if (material == null)
        {
            Graphics.Blit(source, destination);
            return;
        }

        var grade = PostPass.Current;
        material.SetVector("_Tint", new Vector4(grade.TintR, grade.TintG, grade.TintB, 1f));
        material.SetFloat("_Saturation", grade.Saturation);
        material.SetFloat("_Exposure", PostPass.Exposure);

        if (view.targetTexture != null || grade.Bloom <= 0.001f)
        {
            Graphics.Blit(source, destination, material, GradeOnly);
            return;
        }

        var width = Mathf.Max(1, source.width / 2);
        var height = Mathf.Max(1, source.height / 2);
        var a = RenderTexture.GetTemporary(width, height, 0, source.format);
        var b = RenderTexture.GetTemporary(width, height, 0, source.format);

        material.SetFloat("_Threshold", grade.BloomThreshold);
        material.SetFloat("_BloomAmount", grade.Bloom);
        Graphics.Blit(source, a, material, Prefilter);

        material.SetVector("_Step", new Vector4(1f / width, 0f, 0f, 0f));
        Graphics.Blit(a, b, material, Blur);
        material.SetVector("_Step", new Vector4(0f, 1f / height, 0f, 0f));
        Graphics.Blit(b, a, material, Blur);

        material.SetTexture("_Bloom", a);
        Graphics.Blit(source, destination, material, Composite);

        RenderTexture.ReleaseTemporary(a);
        RenderTexture.ReleaseTemporary(b);
    }
}
