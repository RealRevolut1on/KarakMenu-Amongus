using System.Collections.Generic;
using UnityEngine;

namespace KarakMenu;

// When a Phantom vanishes, the game fades their cosmetics out completely.
// This draws a lightweight colored body overlay matching each vanished
// Phantom's real player color so their position is still readable.
public static class PhantomSilhouette
{
    private const float SilhouetteAlpha = 0.55f;

    private sealed class Overlay
    {
        public GameObject Root;
        public SpriteRenderer Renderer;
        public Material Material;
    }

    private static readonly Dictionary<int, Overlay> _overlays = new();

    public static void Tick(PlayerPhysics playerPhysics)
    {
        try
        {
            var player = playerPhysics != null ? playerPhysics.myPlayer : null;
            if (player == null || player.Data == null) return;

            bool show = CheatToggles.seePhantomSilhouette
                && !player.Data.IsDead
                && MeetingHud.Instance == null;

            PhantomRole role = null;
            if (show)
            {
                role = player.Data.Role as PhantomRole;
                show = role != null && role.isInvisible && !role.fading;
            }

            SpriteRenderer body = null;
            if (show)
            {
                var cosmetics = player.cosmetics;
                if (cosmetics == null) show = false;
                else
                {
                    var bodySprite = cosmetics.GetCurrentBodySprite();
                    body = bodySprite != null ? bodySprite.BodySprite : null;
                    if (body == null || body.sprite == null || body.sharedMaterial == null)
                        show = false;
                }
            }

            if (!show)
            {
                if (_overlays.TryGetValue(player.PlayerId, out var hidden) && hidden.Renderer != null)
                    hidden.Renderer.enabled = false;
                return;
            }

            if (!_overlays.TryGetValue(player.PlayerId, out var overlay) || overlay.Root == null)
            {
                if (overlay != null && overlay.Material != null) Object.Destroy(overlay.Material);
                overlay = CreateOverlay(player, body);
                _overlays[player.PlayerId] = overlay;
            }

            UpdateOverlay(overlay, player, body);
        }
        catch { }
    }

    private static Overlay CreateOverlay(PlayerControl player, SpriteRenderer body)
    {
        var root = new GameObject("KarakPhantomSilhouette");
        var parent = body.transform.parent != null ? body.transform.parent : player.transform;
        root.transform.SetParent(parent, false);

        var spriteRenderer = root.AddComponent<SpriteRenderer>();
        var material = new Material(body.sharedMaterial);
        spriteRenderer.sharedMaterial = material;
        spriteRenderer.sprite = body.sprite;
        spriteRenderer.enabled = true;

        return new Overlay
        {
            Root = root,
            Renderer = spriteRenderer,
            Material = material
        };
    }

    private static void UpdateOverlay(Overlay overlay, PlayerControl player, SpriteRenderer body)
    {
        var root = overlay.Root;
        var parent = body.transform.parent != null ? body.transform.parent : player.transform;
        if (root.transform.parent != parent)
            root.transform.SetParent(parent, false);

        if (parent == body.transform.parent)
        {
            root.transform.localPosition = body.transform.localPosition;
            root.transform.localRotation = body.transform.localRotation;
            root.transform.localScale = body.transform.localScale;
        }
        else
        {
            root.transform.position = body.transform.position;
            root.transform.rotation = body.transform.rotation;
            root.transform.localScale = body.transform.lossyScale;
        }

        overlay.Renderer.sprite = body.sprite;
        overlay.Renderer.flipX = body.flipX;
        overlay.Renderer.flipY = body.flipY;
        overlay.Renderer.sortingLayerID = body.sortingLayerID;
        overlay.Renderer.sortingOrder = body.sortingOrder;
        overlay.Renderer.color = new Color(1f, 1f, 1f, SilhouetteAlpha);

        Color color = player.Data.Color;
        color.a = 1f;
        overlay.Material.SetColor(PlayerMaterial.BodyColor, color);
        overlay.Material.SetColor(PlayerMaterial.BackColor, color);
        overlay.Material.SetColor(PlayerMaterial.VisorColor, color);
        overlay.Renderer.enabled = true;
    }
}
