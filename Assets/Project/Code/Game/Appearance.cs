public interface Appearance
{
    public void TurnRight();
    public void TurnLeft();
    public void TurnUp();
    public void TurnDown();
    public void GoIdle();
}

public interface EightDirectionAppearance : Appearance
{
    public void TurnUpRight();
    public void TurnUpLeft();
    public void TurnDownRight();
    public void TurnDownLeft();
}
