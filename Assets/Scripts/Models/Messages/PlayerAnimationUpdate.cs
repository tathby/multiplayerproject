using System.Collections.Generic;

public class PlayerAnimationUpdate
{
    public int ShortNameHash { get; private set; }
    public PlayerAnimationUpdate(Dictionary<string, object> data)
    {
        ShortNameHash = int.Parse(data["shortNameHash"].ToString());
    }
}
