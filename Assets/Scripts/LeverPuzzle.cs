using UnityEngine;

public class LeverPuzzle : MonoBehaviour
{
    [SerializeField] Lever[] correctOrder;
    [SerializeField] PuzzleDoor puzzleDoor;

    [Header("Audio")]
    [SerializeField] AudioSource solvedAudio;
    [SerializeField] AudioClip solvedClip;

    int nextIndex;
    bool isConfigured;

    public bool IsSolved { get; private set; }

    void Awake()
    {
        isConfigured = ValidateConfiguration();
        if (!isConfigured)
            Debug.LogError("拉杆谜题需要配置不重复的拉杆，且每个拉杆都要引用本谜题。", this);
    }

    bool ValidateConfiguration()
    {
        if (correctOrder == null || correctOrder.Length == 0)
            return false;

        for (int i = 0; i < correctOrder.Length; i++)
        {
            Lever current = correctOrder[i];
            if (current == null || current.Puzzle != this || current.Number < 1)
                return false;

            for (int j = 0; j < i; j++)
            {
                if (correctOrder[j].Number == current.Number)
                    return false;
            }
        }

        return true;
    }

    public void TryPull(Lever lever, PlayerInteraction player)
    {
        if (IsSolved)
            return;

        if (!isConfigured)
        {
            player.ShowMessage("拉杆谜题配置有误");
            return;
        }

        if (lever == null || System.Array.IndexOf(correctOrder, lever) < 0)
        {
            player.ShowMessage("该拉杆未加入谜题");
            return;
        }

        if (correctOrder[nextIndex] != lever)
        {
            ResetLevers();
            player.ShowMessage("顺序错误，拉杆已复位");
            return;
        }

        lever.SetPulled(true);
        nextIndex++;

        if (nextIndex == correctOrder.Length)
        {
            IsSolved = true;
            if (solvedAudio != null && solvedClip != null)
                solvedAudio.PlayOneShot(solvedClip);
            player.ShowMessage("谜题已完成");
            puzzleDoor.Open();
        }
    }

    void ResetLevers()
    {
        nextIndex = 0;
        foreach (Lever lever in correctOrder)
            lever.SetPulled(false);
    }
}
