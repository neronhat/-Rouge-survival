using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Chatmanager : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Prechatitem;

    public List<GameObject> listItem;

    public GameObject HandleContent;

    public float RateSpaceY;
    public float spaceY;

    // public List<string> listcontent = new List<string>();
    private List<string> listcontent = new List<string>()
    {
        "My carry is so useless, I'm starting to think his keyboard is just a prop.",
        "You play like your mouse only has one button—and it’s broken.",
        "Playing support in this game feels like babysitting a room full of head injuries.",
        "You ult like you're trying to help the enemy win faster.",
        "If feeding was a job, you'd be CEO by now.",
        "Your farm is so bad, I'm convinced you're allergic to gold.",
        "My team is a horror movie—except the monsters are on our side.",
        "You buying wards is rarer than Roshan dropping cheese on the first kill.",
        "You ping like you have a strategy, but your gameplay says otherwise.",
        "At this point, I think the creeps have better decision-making than our mid.",
        "You make Techies look like a noble profession.",
        "I’ve seen bots make fewer mistakes than you.",
        "You're not throwing, you're *committing* to failure.",
        "That moment when you realize your carry thinks 'last hits' is a suggestion.",
        "Died again? Don’t worry. Gravity affects your brain too.",
        "You play like you’re trying to speedrun MMR loss.",
        "Even Roshan has more lane presence than you.",
        "Your ganks are like ghost stories—everyone talks about them but no one's seen one.",
        "Your item build looks like a cry for help.",
        "Did you buy BKB for the active or just for the color?",
        "You make playing Dota feel like a punishment for sins I haven’t committed.",
        "You’re not the carry. You’re just carrying our hopes... straight to hell.",
        "My MMR dropped faster than your KDA.",
        "Why do you even have a mic if all you say is 'my bad' every two minutes?",
        "Your map awareness died before the game even started.",
        "You farm slower than a grandma using dial-up.",
        "Your MMR is lower than my FPS during a teamfight.",
        "If stupidity was a hero, you'd be a hard carry.",
        "Your plays hurt more than Techies mines.",
        "Playing with you makes me want to uninstall real life.",
        "Even Valve can’t patch how bad you are.",
        "You're like a ward—stationary, and no one wants to be near you.",
        "Your positioning makes me question gravity.",
        "If you were a neutral creep, I’d still skip you.",
        "You chase kills like you’re late for your own funeral.",
        "Your ult was so off, it must’ve been aimed at your will to live.",
        "Your playstyle is proof natural selection has a sense of humor.",
        "Our tower defense is better without defenders.",
        "If brains were MMR, you’d still be in Herald.",
        "You play like your mouse is haunted.",
        "I’ve seen abandoners do more damage than you.",
        "You must be a new hero: Lord of Disappointments.",
        "You buyback just to die again. That’s commitment.",
        "You make ranked feel like therapy—except it makes me worse.",
        "My disappointment is jungling full-time now.",
        "Even Pudge hooks can't drag your gameplay back from hell.",
        "If this was chess, you'd still manage to lose as a pawn.",
        "I’ve seen more synergy in random pub karaoke teams.",
        "Your reflexes make towers look fast.",
        "You solo queued and still managed to ruin *our* party.",
        "You pick Sniper and hide like your problems.",
        "Every time you click, an angel loses their MMR.",
        "Your hero isn't the only one inting—your brain is too.",
        "If feeding was illegal, you'd be serving life.",
        "You farm jungle like you're growing crops in a drought.",
        "The enemy team should thank you for your contributions.",
        "You think you're the protagonist, but you're just comic relief.",
        "We don't need the enemy to throw. We have you.",
        "Dota is a 5v5 game, but we only have 4.5 players right now.",
        "Your kills are so rare, IceFrog made them mythic.",
        "You treat the map like it's lava.",
        "Playing with you is like speedrunning depression.",
        "You’ve died so much I’m starting to believe in reincarnation.",
        "Why call it 'strategy' when you clearly clicked randomly?",
        "You play like the tutorial lied to you.",
        "Your MMR is in witness protection.",
        "You're not bad, you’re just consistently terrible.",
        "You use your ult like it has a cooldown of 5 years.",
        "The enemy team gave you MVP—for being their best asset.",
        "Are you lagging or is that just your personality?",
        "You roam like a ghost—useless and only shows up to haunt.",
        "You miss so many skill shots I think your mouse hates you.",
        "You're the plot twist that ruined the whole game.",
        "Teamfight? More like team fright—you disappeared again.",
        "You dying is more predictable than day/night cycle.",
        "Your lane presence is as real as Valve's balance updates.",
        "You ping like Morse code from a sinking ship.",
        "It’s not Dota 2 anymore. It’s Dota 2 vs. You.",
        "You have the situational awareness of a potato.",
        "You’re like a rune: appears randomly and often does nothing.",
        "Your best move was not showing up to lane.",
        "You must be cosplaying as a bot today.",
        "That miss was so wide it hit a different match.",
        "Your gold per minute is in the negatives somehow.",
        "We didn’t lose the game. We lost *you* 40 minutes ago.",
        "Playing with you makes me miss school group projects.",
        "Even Dire creeps are judging you now.",
        "Your carry potential is carried away.",
        "You’re proof that matchmaking is RNG hell.",
        "You ulted nothing again. Classic performance art.",
        "You push lanes like you’re scared of commitment.",
        "Your net worth is lower than your IQ.",
        "You make Shadow Fiend look like a healer.",
        "I've seen better coordination at a toddler's birthday party.",
        "We’d win if you disconnected.",
        "Your gameplay is the best argument for surrender buttons.",
        "You’re like Arc Warden: nobody wants a duplicate of you.",
        "Every time you ping, a teammate loses hope.",
        "You play like you learned Dota from TikTok clips.",
        "I’d rather 1v5 than play with you again."
    };


    public int numberchat;
    public int Maxnumberchat;


    IEnumerator genChat()
    {
        var a = Random.Range(1, 6);
        yield return new WaitForSeconds(a);
        setchac();
        if (numberchat < Maxnumberchat)
        {
            StartCoroutine(genChat());
        }
        else StopCoroutine(genChat());
    }





    public void setchac()
    {
        if (FriendManager.instance.listName2.Count == 0 || listcontent.Count == 0)
        {
            Debug.LogWarning("listName2 or listcontent is empty.");
            return;
        }

        int ranChac = Random.Range(0, FriendManager.instance.listName2.Count);
        int ranContent = Random.Range(0, listcontent.Count);

        spaceY = RateSpaceY;
        RectTransform handleRect = HandleContent.GetComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(0, handleRect.rect.height + spaceY);

        GameObject a = Instantiate(Prechatitem);
        listItem.Add(a);
        a.transform.SetParent(HandleContent.transform, false);
        a.transform.localScale = Vector3.one;
        a.transform.localPosition = Vector3.zero;

        a.GetComponentInChildren<TextMeshProUGUI>().text =
            FriendManager.instance.listName2[ranChac] + ": " + listcontent[ranContent];

        numberchat++;
    }



    void Start()
    {
        StartCoroutine(genChat());
    }

    // Update is called once per frame
    void Update()   
    {
       // Debug.Log(Random.Range(0, this.GetComponent<FriendManager>().listName.Count - 1));
    }
}
