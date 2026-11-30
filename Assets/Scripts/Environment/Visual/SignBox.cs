using TMPro;
using UnityEngine;

// A painted box around a floor sign, as a building marks its floor lines, sized to the text and
// refitted when the text changes. On the sign's own layer, so a mirror-only sign's box is too.
[RequireComponent(typeof(TextMeshPro))]
public class SignBox : MonoBehaviour
{
    private const float Pad = 0.35f;
    private const float Line = 0.07f;

    private static Material paint;
    private static Mesh quad;

    private readonly MeshRenderer[] edges = new MeshRenderer[4];
    private TextMeshPro label;
    private MaterialPropertyBlock block;
    private string fitted;
    private int layer = -1;

    private void Awake()
    {
        label = GetComponent<TextMeshPro>();
        block = new MaterialPropertyBlock();
        for (var i = 0; i < edges.Length; i++)
        {
            edges[i] = MakeEdge(i);
        }
    }

    private void LateUpdate()
    {
        if (gameObject.layer != layer)
        {
            layer = gameObject.layer;
            for (var i = 0; i < edges.Length; i++)
            {
                edges[i].gameObject.layer = layer;
            }
        }

        // Same string object means nothing to refit; signs change text rarely.
        if (ReferenceEquals(fitted, label.text))
        {
            return;
        }

        Fit();
    }

    private void Fit()
    {
        fitted = label.text;
        var shown = !string.IsNullOrEmpty(fitted);
        var size = shown ? label.GetPreferredValues(fitted) : Vector2.zero;
        var width = size.x + Pad * 2f;
        var height = size.y + Pad;

        Place(edges[0], 0f, height * 0.5f, width, Line);
        Place(edges[1], 0f, -height * 0.5f, width, Line);
        Place(edges[2], -width * 0.5f, 0f, Line, height);
        Place(edges[3], width * 0.5f, 0f, Line, height);

        // Fainter than the letters, as old paint is.
        var colour = label.color;
        block.SetColor("_Color", new Color(colour.r, colour.g, colour.b, colour.a * 0.55f));
        for (var i = 0; i < edges.Length; i++)
        {
            edges[i].SetPropertyBlock(block);
            edges[i].gameObject.SetActive(shown);
        }
    }

    private static void Place(Component edge, float x, float y, float width, float height)
    {
        // Just behind the letters, so they draw over the box where they meet.
        edge.transform.localPosition = new Vector3(x, y, 0.004f);
        edge.transform.localScale = new Vector3(width, height, 1f);
    }

    private MeshRenderer MakeEdge(int i)
    {
        var go = new GameObject("Edge" + i);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = Quad();
        var renderer = go.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = Paint();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        return renderer;
    }

    // Sprites/Default is always in the build, and draws a flat, see-through colour.
    private static Material Paint()
    {
        return paint ??= new Material(Shader.Find("Sprites/Default")) { name = "SignPaint" };
    }

    private static Mesh Quad()
    {
        if (quad != null)
        {
            return quad;
        }

        quad = new Mesh { name = "SignEdge" };
        quad.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f) };
        quad.uv = new[] { Vector2.zero, Vector2.right, Vector2.up, Vector2.one };
        quad.triangles = new[] { 0, 2, 1, 2, 3, 1 };
        quad.RecalculateNormals();
        return quad;
    }
}
