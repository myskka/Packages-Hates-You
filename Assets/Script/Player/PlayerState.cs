using System;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public enum states
    {
        RUN,
        TRICK,
        DAMAGE,
        ROWDY
    }

    public states currState = states.RUN;
    [SerializeField] public PackageRowdyQTE QTE;
    [SerializeField] public PackageHealth packageState;

    public void ChangePlayerState(states InputStates)
    {
        currState = InputStates;

        switch (currState)
        {
            case PlayerState.states.RUN:
                QTE.OutRowd();
                break;
            case PlayerState.states.ROWDY:
                QTE.ResetRowdy();
                break;
            case PlayerState.states.DAMAGE:
                QTE.OutRowd();
                break;
            case PlayerState.states.TRICK:
                QTE.OutRowd();
                break;
        }
    }

    private void Update()
    {
        if (currState == states.ROWDY)
        {
            QTE.InRowdy();

            if (packageState.currState != PackageHealth.PackageState.ROWDY)
            {
                ChangePlayerState(states.RUN);
                QTE.OutRowd();
            }
        }
    }
}
