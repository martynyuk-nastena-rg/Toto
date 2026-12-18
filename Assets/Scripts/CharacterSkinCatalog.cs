using System;
using UnityEngine;

public static class CharacterSkinCatalog
{
    public const int Toto = 0;
    public const int Chernysh = 1;
    public const int RabbitSkin = 2;
    public const int BearSkin = 3;

    private static Sprite[] totoSprites;
    private static Sprite[] chernyshSprites;
    private static Sprite[] rabbitSprites;
    private static Sprite[] bearSprites;
    private static Sprite rabbitShopPortrait;
    private static Sprite bearShopPortrait;

    public static int GetSelectedCharacter()
    {
        return Mathf.Clamp(PlayerPrefs.GetInt("SelectedPlayableCharacter", Toto), Toto, BearSkin);
    }

    public static bool IsOwned(int characterId)
    {
        if (characterId == Toto || characterId == Chernysh) return true;
        if (characterId == RabbitSkin)
        {
            // Keep the earlier shop purchase as an unlock for the first new hero.
            return PlayerPrefs.GetInt("CharacterBought_Rabbit", PlayerPrefs.GetInt("CharacterBought_2", 0)) == 1;
        }
        return characterId == BearSkin && PlayerPrefs.GetInt("CharacterBought_Bear", 0) == 1;
    }

    public static int GetCost(int characterId)
    {
        if (characterId == RabbitSkin) return 2;
        if (characterId == BearSkin) return 7;
        return 0;
    }

    public static string GetName(int characterId)
    {
        switch (characterId)
        {
            case Toto: return "Тото";
            case Chernysh: return "Черныш";
            case RabbitSkin: return "Заяц";
            case BearSkin: return "Медведь";
            default: return "Персонаж";
        }
    }

    public static void SetOwned(int characterId)
    {
        if (characterId == RabbitSkin) PlayerPrefs.SetInt("CharacterBought_Rabbit", 1);
        if (characterId == BearSkin) PlayerPrefs.SetInt("CharacterBought_Bear", 1);
    }

    public static Sprite GetPortrait(int characterId)
    {
        if (characterId == RabbitSkin)
        {
            if (rabbitShopPortrait == null) rabbitShopPortrait = LoadShopPortrait("ShopPortraits/Rabbit");
            if (rabbitShopPortrait != null) return rabbitShopPortrait;
        }
        if (characterId == BearSkin)
        {
            if (bearShopPortrait == null) bearShopPortrait = LoadShopPortrait("ShopPortraits/Bear");
            if (bearShopPortrait != null) return bearShopPortrait;
        }

        var sprites = LoadSprites(characterId);
        if (sprites == null || sprites.Length == 0) return null;
        string portraitSuffix = characterId == Toto ? "_9" : characterId == Chernysh ? "_3" : "_0";
        return FindSprite(sprites, portraitSuffix) ?? sprites[0];
    }

    private static Sprite LoadShopPortrait(string path)
    {
        var texture = Resources.Load<Texture2D>(path);
        if (texture == null) return null;

        var portrait = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        portrait.name = texture.name + "_ShopPortrait";
        return portrait;
    }

    public static bool TryGetSkinSprites(int characterId, out Sprite left, out Sprite right)
    {
        var sprites = LoadSprites(characterId);
        string leftSuffix = characterId == RabbitSkin ? "_10" : "_10";
        right = FindSprite(sprites, "_0");
        left = FindSprite(sprites, leftSuffix);
        return left != null && right != null;
    }

    private static Sprite[] LoadSprites(int characterId)
    {
        switch (characterId)
        {
            case Toto:
                return totoSprites ?? (totoSprites = Resources.LoadAll<Sprite>("CharacterSkins/Toto"));
            case Chernysh:
                return chernyshSprites ?? (chernyshSprites = Resources.LoadAll<Sprite>("CharacterSkins/Chernysh"));
            case RabbitSkin:
                return rabbitSprites ?? (rabbitSprites = Resources.LoadAll<Sprite>("CharacterSkins/Rabbit"));
            case BearSkin:
                return bearSprites ?? (bearSprites = Resources.LoadAll<Sprite>("CharacterSkins/Bear"));
            default:
                return Array.Empty<Sprite>();
        }
    }

    private static Sprite FindSprite(Sprite[] sprites, string suffix)
    {
        if (sprites == null) return null;
        foreach (var sprite in sprites)
        {
            if (sprite != null && sprite.name.EndsWith(suffix, StringComparison.Ordinal))
                return sprite;
        }
        return null;
    }
}
