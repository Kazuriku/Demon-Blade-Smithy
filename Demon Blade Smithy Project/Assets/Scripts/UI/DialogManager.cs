using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class DialogLine
{
    public string speaker;
    [TextArea(2, 4)]
    public string message;

    public DialogLine(string speaker, string message)
    {
        this.speaker = speaker;
        this.message = message;
    }
}

[Serializable]
public class StorySequence
{
    public int triggerStageIndex; // 0 for Stage 1, 10 for Stage 11, etc. (-1 for special triggers)
    public string chapterTitle;
    public List<DialogLine> lines = new List<DialogLine>();
}

public class DialogManager : MonoBehaviour
{
    public static DialogManager Instance { get; private set; }

    [Header("UI References")]
    public GameObject dialogOverlay;
    public GameObject chapterBannerObj;
    public TextMeshProUGUI chapterTitleText;
    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI messageText;
    public Button nextButton;
    public Button skipButton;

    [Header("Settings")]
    public float typeSpeed = 0.03f;

    [Header("Story Data")]
    public List<StorySequence> stageStories = new List<StorySequence>();
    public StorySequence finalBossIntroSequence;
    public StorySequence finalBossDefeatedSequence;

    public bool IsDialogActive { get; private set; }

    private Queue<DialogLine> currentLines = new Queue<DialogLine>();
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string currentFullText = "";
    private Action onDialogComplete;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        InitializeDefaultStoriesIfEmpty();
    }

    private void Start()
    {
        if (dialogOverlay != null)
        {
            PolishDialogLayout();
            dialogOverlay.SetActive(false);
        }

        if (messageText != null)
        {
            messageText.enableAutoSizing = true;
            messageText.fontSizeMin = 20f;
            messageText.fontSizeMax = 28f;
        }
        if (speakerText != null)
        {
            speakerText.enableAutoSizing = true;
            speakerText.fontSizeMin = 18f;
            speakerText.fontSizeMax = 26f;
        }
        if (chapterTitleText != null)
        {
            chapterTitleText.enableAutoSizing = true;
            chapterTitleText.fontSizeMin = 20f;
            chapterTitleText.fontSizeMax = 30f;
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextClicked);
        }

        if (skipButton != null)
        {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(SkipDialog);
        }
    }

    public void InitializeDefaultStoriesIfEmpty()
    {
        stageStories = new List<StorySequence>
        {
            // Stage 1 (index 0)
            new StorySequence
            {
                triggerStageIndex = 0,
                chapterTitle = "제1막 : 요도를 벼렸다는 소문",
                lines = new List<DialogLine>
                {
                    new DialogLine("나레이션", "붉은 달이 마을 어귀의 도리이 위로 걸린 밤. 꺼져가던 대장간의 화로가 이유 없이 붉게 치솟았다."),
                    new DialogLine("츠무미", "실례합니다, 대장장이님. 신사 뒤편 산길에... 기이한 것들이 내려오고 있어요."),
                    new DialogLine("대장장이", "신사 무녀가 한밤중에 땀을 뻘뻘 흘리며 찾아올 일은 아니지. 빗자루 대신 목도를 쥐고 있군."),
                    new DialogLine("츠무미", "부적도, 결계도 통하지 않았어요. 신사 어르신들은 그저 산신령이 노하셨다며 문만 걸어 잠그셨죠."),
                    new DialogLine("츠무미", "하지만 저것들은 산의 정령이 아니에요. 공기 자체가 썩은 쇳냄새로 물들어 있었어요."),
                    new DialogLine("대장장이", "그래서 날 찾아왔나? 마을에서 가장 외진 곳에 박혀 농기구나 고치는 늙은이를."),
                    new DialogLine("츠무미", "마을 사람들이 쉬쉬하는 소문을 들었습니다. 당신이 예전에... 요괴를 베는 '요도'를 만든 적이 있다고요."),
                    new DialogLine("대장장이", "...헛소문이다. 내가 만든 건 죄다 무른 철덩이뿐이야. 다만—"),
                    new DialogLine("대장장이", "네 손에 들린 그 목도로는 마을 입구조차 못 버티겠군. 기다려라. 당장 쓸 만한 쇠부터 두드려주지.")
                }
            },

            // Stage 6 (index 5)
            new StorySequence
            {
                triggerStageIndex = 5,
                chapterTitle = "제2막 : 신사의 금서와 깨진 동경",
                lines = new List<DialogLine>
                {
                    new DialogLine("츠무미", "대장장이님, 요괴들이 사라진 자리에 이상한 파편이 남았어요. 쇠도 아니고, 뼈도 아닌 검은 조각이에요."),
                    new DialogLine("대장장이", "이건 이계의 잔재다. 저승과 이승 사이의 문이 헐거워졌다는 뜻이지."),
                    new DialogLine("츠무미", "이계의 문... 혹시 신사 본전 바닥에 숨겨져 있던 '검은 족자'와 관련이 있을까요?"),
                    new DialogLine("대장장이", "검은 족자? 신사에 그런 게 있었나."),
                    new DialogLine("츠무미", "네. 역대 주지 스님들만 열람하던 기록인데, 어젯밤 결계가 깨지면서 상자가 열려버렸어요."),
                    new DialogLine("츠무미", "거기엔 '200년 전, 봉인이 흔들리는 날 깨진 동경이 붉게 물든다'고 적혀 있었어요. 마침 제 품에 이 깨진 청동 거울이—"),
                    new DialogLine("대장장이", "잠깐. 그 거울, 이리 내밀어 봐라. ...뒷면에 새겨진 문양이 특이하군."),
                    new DialogLine("츠무미", "아시는 문양인가요? 신사에서도 아무도 뜻을 모르는 오래된 각인이라던데."),
                    new DialogLine("대장장이", "아니. 처음 본다. ...단지, 화로 밑바닥에 깔린 주물 틀과 닮았을 뿐이야. 신경 쓰지 말고 앞만 봐라.")
                }
            },

            // Stage 11 (index 10)
            new StorySequence
            {
                triggerStageIndex = 10,
                chapterTitle = "제3막 : 이계의 틈, 꺼지지 않는 재",
                lines = new List<DialogLine>
                {
                    new DialogLine("나레이션", "숲의 안개가 짙어지며, 허공이 종잇장처럼 갈라진 틈 사이로 요괴들이 기어 나오기 시작했다."),
                    new DialogLine("츠무미", "숫자가 줄어들지 않아요. 베어내도 저 어두운 틈에서 끝없이 넘어오고 있어요."),
                    new DialogLine("대장장이", "우연히 새어 나오는 게 아니다. 누군가 저쪽에서 억지로 문을 밀어 열고 있어."),
                    new DialogLine("츠무미", "이상한 점도 하나 더 있어요. 요괴들이 마을 전체를 습격하는 게 아니라, 꼭 신사와 이 대장간 방향으로만 몰려들어요."),
                    new DialogLine("대장장이", "...표적이 정해져 있다는 소리군."),
                    new DialogLine("츠무미", "대장장이님, 아까 요괴의 피가 화로에 튀었을 때 보셨어요? 불이 꺼지기는커녕, 시퍼렇게 타올랐잖아요."),
                    new DialogLine("츠무미", "정말로 평범한 화로가 맞나요? 그리고 당신 왼손바닥의 그 흉터... 불에 덴 자국이 아니라, 칼날을 맨손으로 쥔 자국 같던데요."),
                    new DialogLine("대장장이", "무녀는 눈썰미가 지나치게 좋으면 오래 못 산다, 츠무미."),
                    new DialogLine("츠무미", "숨기셔도 괜찮아요. 대신 한 가지만 약속해 주세요. 제 검이 부러지는 날에도, 당신이 먼저 도망치지는 않겠다고요."),
                    new DialogLine("대장장이", "흥. 내 화로 앞에서 도망친 쇠쟁이는 없다. 다음 놈들이 온다, 자세 잡아라.")
                }
            },

            // Stage 16 (index 15)
            new StorySequence
            {
                triggerStageIndex = 15,
                chapterTitle = "제4막 : 붉은 인장과 첫 번째 의문",
                lines = new List<DialogLine>
                {
                    new DialogLine("츠무미", "잠시만요! 방금 쓰러뜨린 요괴의 갑옷 안쪽에서... 신사의 부적이 나왔어요!"),
                    new DialogLine("대장장이", "신사의 부적이라고? 200년 전 봉인에 쓰였던 것인가."),
                    new DialogLine("츠무미", "아니요, 먹물이 마른 지 채 열흘도 안 된 새 부적이에요. 누군가 마을 안에서 이계의 틈을 넓히고 있다는 뜻이에요!"),
                    new DialogLine("대장장이", "마을 안에 내통자가 있다... 과연 그럴까."),
                    new DialogLine("츠무미", "무슨 뜻이세요? 신사 장로님들 중에 배신자가 있는 게 아닐까요?"),
                    new DialogLine("대장장이", "냄새를 맡아봐라. 이 부적에 묻은 건 먹물이 아니라 요괴의 잿가루다. 누군가 신사의 인장을 본떠 가짜 단서를 흘린 거지."),
                    new DialogLine("츠무미", "그럼 왜 굳이 우리더러 마을을 의심하게 만들려는 거죠?"),
                    new DialogLine("대장장이", "지켜야 할 마을을 의심하게 만들면, 네 칼끝이 무뎌지니까. 놈은 네가 무녀라는 걸 아주 잘 알고 있어."),
                    new DialogLine("츠무미", "...소름이 돋네요. 적의 얼굴도 모르는데, 적은 우리를 손바닥 보듯 들여다보고 있어요.")
                }
            },

            // Stage 21 (index 20)
            new StorySequence
            {
                triggerStageIndex = 20,
                chapterTitle = "제5막 : 반전 — 어둠 너머의 이름",
                lines = new List<DialogLine>
                {
                    new DialogLine("이계의 목소리", "—그 망치질 소리. 이백 년이 흘렀는데도 귓가에 선명하구나."),
                    new DialogLine("츠무미", "누구야?! 사방이 고요한데... 제 깨진 동경에서 목소리가 울리고 있어요!"),
                    new DialogLine("이계의 목소리", "하하하! 신사의 족자 따위를 뒤지고 다니더군. 그거야 내가 심심풀이로 남겨둔 미끼였다. 거울 역시 마찬가지지."),
                    new DialogLine("대장장이", "...네놈이 이계의 틈을 여는 흑막이군."),
                    new DialogLine("이계의 목소리", "흑막? 섭섭하군. 내 이름은 '쿠로가네'. 이백 년 전, 이 땅을 통째로 삼키려다 너희 둘에게 발목이 잡힌 대요괴다."),
                    new DialogLine("츠무미", "너희 둘이라니... 저와 대장장이님을 말하는 건가요? 우린 아직 스물도, 마흔도 채 안 된—"),
                    new DialogLine("이계의 목소리", "피와 뼈는 바뀌었으나 영혼의 냄새는 속이지 못한다. 이백 년 전 나를 봉인한 무녀와 대장장이의 환생들이여."),
                    new DialogLine("이계의 목소리", "세상을 집어삼키는 건 언제든 할 수 있지. 하지만 그 전에... 나를 이백 년 동안 썩혀둔 대가부터 이 작은 마을에서 똑똑히 받아내겠다."),
                    new DialogLine("대장장이", "복수가 먼저라... 대요괴치고는 속이 꽤 좁군."),
                    new DialogLine("이계의 목소리", "입은 여전하구나, 쇠쟁이. 네가 쥔 망치가 이번에도 나를 가둘 수 있을지, 천천히 구경해 주마.")
                }
            },

            // Stage 26 (index 25)
            new StorySequence
            {
                triggerStageIndex = 25,
                chapterTitle = "제6막 : 이백 년 전의 그림자",
                lines = new List<DialogLine>
                {
                    new DialogLine("츠무미", "환생이라니... 믿기지 않아요. 하지만 아까 그 목소리를 들었을 때, 이상하게도 손이 먼저 검을 고쳐 쥐었어요."),
                    new DialogLine("대장장이", "전생 따윈 중요하지 않다. 지금 당장 마을 앞을 가로막은 놈들을 베는 게 전부야."),
                    new DialogLine("츠무미", "대장장이님, 솔직히 말해 주세요. 마을에 떠돌던 '요도를 만들었다'는 소문... 사실은 당신이 아니라, 200년 전의 이야기였던 거죠?"),
                    new DialogLine("대장장이", "...반은 맞고, 반은 틀렸다."),
                    new DialogLine("츠무미", "네?"),
                    new DialogLine("대장장이", "3년 전, 나는 이 대장간 땅바닥에서 부러진 검신 하나를 파냈다. 그걸 녹여 다시 벼려냈을 때, 마을 사람들이 시퍼런 불꽃을 보고 요도라 수군거렸지."),
                    new DialogLine("대장장이", "그땐 그냥 불순물이 섞인 낡은 쇠인 줄만 알았다. 하지만 이제야 아귀가 맞는군."),
                    new DialogLine("츠무미", "그럼 그 부러진 검신이 200년 전 대요괴를 봉인했던 검의 조각이었단 말씀이세요?"),
                    new DialogLine("대장장이", "그래. 그리고 그 검을 녹여낸 날부터, 이 마을의 봉인이 미세하게 금이 가기 시작했을지도 모르지."),
                    new DialogLine("츠무미", "...당신 탓이 아니에요. 어차피 200년 된 봉인이었다면 언젠가는 낡아 부서졌을 테니까요. 자책할 시간도 아까워요.")
                }
            },

            // Stage 31 (index 30)
            new StorySequence
            {
                triggerStageIndex = 30,
                chapterTitle = "제7막 : 반전 — 봉인의 진짜 위치",
                lines = new List<DialogLine>
                {
                    new DialogLine("츠무미", "이상해요, 대장장이님. 산 중턱의 봉인석까지 도달했는데... 봉인석엔 금 하나 가 있지 않아요!"),
                    new DialogLine("대장장이", "뭐라고? 봉인석이 멀쩡하다면, 요괴들은 대체 어디서 쏟아져 나오는 거지?"),
                    new DialogLine("츠무미", "봉인석 뒷면에 누군가 칼끝으로 긁어놓은 글씨가 있어요. '진짜 자물쇠는 신사에 없다. 불이 꺼지지 않는 곳에 있다.'"),
                    new DialogLine("나레이션", "그 순간, 산 아래 마을 한가운데— 대장간의 굴뚝에서 검은 연기가 하늘을 찌르듯 솟구쳤다."),
                    new DialogLine("대장장이", "...젠장. 산 위의 봉인석도, 신사의 족자도 전부 눈속임이었어."),
                    new DialogLine("츠무미", "설마... 200년 전 대요괴 쿠로가네를 가둔 봉인 자체가, 대장장이님의 '화로'였던 건가요?!"),
                    new DialogLine("대장장이", "그래서 화로 밑바닥에 꺼지지 않는 검은 불씨가 남아 있었던 거다. 200년 동안 대장장이들이 매일 쇠를 달구며 그 불씨를 짓눌러 왔던 셈이지."),
                    new DialogLine("츠무미", "그럼 우리가 강해지려고 화로의 불을 키울수록... 오히려 봉인의 열기가 요괴를 깨우고 있었던 건가요?!"),
                    new DialogLine("대장장이", "멈출 수 없다. 지금 화로를 끄면 짓누르던 무게가 사라져 놈이 당장 튀어나온다. 오히려 불을 끝까지 올려, 놈이 빠져나오기 전에 목을 칠 검을 완성해야 해.")
                }
            },

            // Stage 36 (index 35)
            new StorySequence
            {
                triggerStageIndex = 35,
                chapterTitle = "제8막 : 반전 — 지워진 이름의 진실",
                lines = new List<DialogLine>
                {
                    new DialogLine("쿠로가네", "드디어 눈치챘군. 네놈의 발밑에서 이백 년 동안 숯불 취급을 당해온 내 심정을 조금은 알겠느냐."),
                    new DialogLine("츠무미", "잠깐, 이상해. 200년 전 우리 전생이 너를 봉인할 때, 왜 신사 기록에서 두 사람의 이름까지 전부 지워버린 거지?"),
                    new DialogLine("쿠로가네", "크하하! 모르고 있었나? 너희 전생이 기록을 지운 게 아니다. 내가 부하들을 시켜 지운 것도 아니지."),
                    new DialogLine("쿠로가네", "200년 전, 그 마을 사람들이 직접 두 사람의 이름을 파내고 쫓아냈던 것이다. 요도를 만든 저주받은 대장장이와, 요괴의 피를 뒤집어쓴 부정한 무녀라며!"),
                    new DialogLine("츠무미", "...뭐라고요?"),
                    new DialogLine("쿠로가네", "목숨 걸고 지켜준 마을에게 버림받고도, 그 멍청한 것들은 마지막까지 마을 한복판에 화로를 세워 나를 봉인했다. 그리고 이제 그 후손들은 너희가 누구인지조차 모르지."),
                    new DialogLine("쿠로가네", "어떠냐, 무녀야. 그래도 이 배은망덕한 마을을 위해 계속 검을 휘두를 텐가?"),
                    new DialogLine("츠무미", "......"),
                    new DialogLine("츠무미", "200년 전 사람들이 그랬다고 해도, 지금 신사 아래에서 밥을 짓고 잠든 아이들은 아무 죄가 없어요. 전생의 원한까지 내가 떠안을 의무는 없으니까."),
                    new DialogLine("대장장이", "잘 말했다, 츠무미. 게다가 난 애초에 칭찬받으려고 망치를 든 적이 없다. 내 화로를 건드린 놈에게 값을 치르게 해줄 뿐이야.")
                }
            },

            // Stage 41 (index 40)
            new StorySequence
            {
                triggerStageIndex = 40,
                chapterTitle = "제9막 : 반전 — 베어낼 수 없는 이유",
                lines = new List<DialogLine>
                {
                    new DialogLine("나레이션", "마을 외곽의 하늘이 완전히 갈라지며, 이계의 성채가 붉은 달 아래 윤곽을 드러냈다."),
                    new DialogLine("쿠로가네", "훌륭하다. 이백 년 전보다 검의 날카로움이 훨씬 매섭군. 하지만 너희는 가장 결정적인 사실을 잊고 있다."),
                    new DialogLine("대장장이", "네놈의 목이 생각보다 단단하다는 소리라면 사양하지."),
                    new DialogLine("쿠로가네", "이백 년 전, 너희 전생이 나를 죽이지 않고 굳이 '봉인'만 했던 이유를 생각해 본 적 있느냐?"),
                    new DialogLine("츠무미", "힘이 부족해서가... 아니었나요?"),
                    new DialogLine("쿠로가네", "어리석긴. 내 육신은 이미 이계의 경계 그 자체와 묶여 있다. 나를 베어 죽이는 순간, 경계가 붕괴하며 이계 전체가 이 마을 위로 쏟아져 내린다!"),
                    new DialogLine("츠무미", "그럴 수가... 그럼 200년 전에도 죽일 수 있었지만, 마을이 휩쓸릴까 봐 일부러 봉인만..."),
                    new DialogLine("쿠로가네", "그래! 결국 너희가 할 수 있는 건 또다시 목숨을 갈아 넣어 임시로 나를 가두는 것뿐이다. 몇 번을 환생해도 이 굴레는 끝나지 않아."),
                    new DialogLine("대장장이", "...200년 전의 내가 왜 검을 스스로 부러뜨렸는지, 이제야 완전히 이해했다."),
                    new DialogLine("츠무미", "대장장이님? 그럼 이 싸움은... 어떻게 끝내야 하죠?"),
                    new DialogLine("대장장이", "걱정 마라. 200년 전의 나와 지금의 나는 다르다. 그땐 시간이 없었지만, 이번엔 네가 충분히 시간을 벌어주었으니까.")
                }
            },

            // Stage 46 (index 45)
            new StorySequence
            {
                triggerStageIndex = 45,
                chapterTitle = "제10막 : 마지막 반전 — 진정한 요도의 의미",
                lines = new List<DialogLine>
                {
                    new DialogLine("츠무미", "대장장이님, 화로의 불빛이... 붉은색도, 푸른색도 아닌 투명한 빛으로 변했어요."),
                    new DialogLine("대장장이", "네가 지금까지 수백 번 베어낸 요괴들의 파편, 그리고 네가 버리고 분해한 수많은 검들... 전부 헛되이 쓴 게 아니다."),
                    new DialogLine("츠무미", "설마 처음부터 무언가를 노리고 계셨던 건가요?"),
                    new DialogLine("대장장이", "네가 이계의 요괴들을 벨 때마다, 칼날에는 '이계와 이승을 잇는 경계의 성질'이 미세하게 스며들었다."),
                    new DialogLine("대장장이", "그 잔재를 모아 화로에서 거듭 제련해 낸 결과, 이제는 생명이 아니라 '경계의 사슬'만 도려내는 칼을 벼릴 수 있게 됐지."),
                    new DialogLine("츠무미", "쿠로가네와 이계의 연결만 끊어낸다면... 마을을 무너뜨리지 않고도 녀석을 끝장낼 수 있다는 거군요!"),
                    new DialogLine("대장장이", "그래. 마을 사람들이 두려워하던 '요도'란, 사람을 미치게 만드는 저주받은 칼이 아니었다."),
                    new DialogLine("대장장이", "요괴와 세계를 잇는 인과마저 베어버리는 칼— 인간이 감히 닿아선 안 될 영역의 철이었기에 요도라 불렸을 뿐."),
                    new DialogLine("츠무미", "200년 전에는 미완성이었던 검을... 우리가 지금 완성하는 거네요."),
                    new DialogLine("대장장이", "마지막 담금질이 끝났다. 자, 받아라 츠무미. 이번엔 봉인이 아니라, 마침표를 찍고 돌아와라."),
                    new DialogLine("츠무미", "네. 반드시 베고 돌아올게요. 화로, 식지 않게 지켜주세요.")
                }
            }
        };

        finalBossIntroSequence = new StorySequence
        {
            triggerStageIndex = 49,
            chapterTitle = "최종막 : 흑철의 대요괴, 쿠로가네",
            lines = new List<DialogLine>
            {
                new DialogLine("쿠로가네", "결국 여기까지 기어올랐구나. 이백 년의 세월을 건너온 쇠쟁이의 칼과, 신사의 무녀여."),
                new DialogLine("츠무미", "더 이상 마을 사람들은 건드리지 못해. 이계의 문은 여기서 닫는다."),
                new DialogLine("쿠로가네", "...잠깐. 네 손에 들린 그 검, 소리가 이상하군. 쇠가 우는 소리가 아니라, 경계가 찢어지는 소리가 나고 있어."),
                new DialogLine("대장장이", "알아채는 게 조금 늦었군, 쿠로가네. 네놈이 자랑하던 불멸의 사슬을 끊기 위해 200년을 기다린 칼이다."),
                new DialogLine("쿠로가네", "감히... 인간 따위가 이계의 인과에 칼을 대려 하다니! 좋다, 그 오만함이 진품인지 내 몸으로 직접 시험해 주마!"),
                new DialogLine("츠무미", "갑니다, 대장장이님. 이백 년의 악연— 여기서 끊어내겠습니다!")
            }
        };

        finalBossDefeatedSequence = new StorySequence
        {
            triggerStageIndex = 50,
            chapterTitle = "종막 : 불씨가 식은 새벽",
            lines = new List<DialogLine>
            {
                new DialogLine("나레이션", "맑은 쇳소리가 밤하늘을 가르자, 붉은 달 아래 매달려 있던 이계의 틈이 소리 없이 닫혔다."),
                new DialogLine("쿠로가네", "...이럴 수가. 경계가 끊어지는데도, 이 세계가 무너지지 않는군."),
                new DialogLine("쿠로가네", "이백 년을 기다린 복수였건만... 두 번 다 같은 쇠망치와, 같은 눈빛에 졌구나. 훌륭한 솜씨였다, 쇠쟁이."),
                new DialogLine("나레이션", "검은 재가 바람에 흩어지고, 200년 동안 꺼지지 않던 대장간 화로의 검은 불씨가 마침내 고요히 식어갔다."),
                new DialogLine("츠무미", "...끝났네요. 산 너머로 해가 뜨고 있어요."),
                new DialogLine("대장장이", "검은 부러지지 않았나?"),
                new DialogLine("츠무미", "날이 조금 이가 나갔지만, 끝까지 버텨줬어요. ...이제 저는 다시 신사로 돌아가 계단을 쓸어야겠네요."),
                new DialogLine("대장장이", "그래. 나도 밀린 농기구나 마저 두드려야지."),
                new DialogLine("츠무미", "대장장이님. 다음에도 혹시 붉은 달이 뜨면— 그땐 소문 듣기 전에 제가 먼저 찾아올게요."),
                new DialogLine("대장장이", "그럴 일은 없겠지만... 차라도 한 잔 끓여두고 기다리지. 수고했다, 츠무미.")
            }
        };
    }

    public bool TryPlayStageStory(int stageIndex, Action onComplete)
    {
        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            if (DataManager.Instance.CurrentData.lastSeenStoryStage >= stageIndex)
            {
                return false;
            }
        }

        StorySequence seq = stageStories.Find(s => s.triggerStageIndex == stageIndex);
        if (seq != null && seq.lines.Count > 0)
        {
            if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
            {
                DataManager.Instance.CurrentData.lastSeenStoryStage = stageIndex;
                DataManager.Instance.SaveGame();
            }
            StartSequence(seq, onComplete);
            return true;
        }

        return false;
    }

    public bool TryPlayFinalBossIntro(Action onComplete)
    {
        if (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
        {
            if (DataManager.Instance.CurrentData.seenFinalBossIntro)
            {
                return false;
            }
            DataManager.Instance.CurrentData.seenFinalBossIntro = true;
            DataManager.Instance.SaveGame();
        }

        if (finalBossIntroSequence != null && finalBossIntroSequence.lines.Count > 0)
        {
            StartSequence(finalBossIntroSequence, onComplete);
            return true;
        }
        return false;
    }

    public bool TryPlayFinalBossDefeated(Action onComplete)
    {
        if (finalBossDefeatedSequence != null && finalBossDefeatedSequence.lines.Count > 0)
        {
            StartSequence(finalBossDefeatedSequence, onComplete);
            return true;
        }
        return false;
    }

    public void StartSequence(StorySequence sequence, Action onComplete = null)
    {
        if (dialogOverlay == null)
        {
            onComplete?.Invoke();
            return;
        }

        IsDialogActive = true;
        onDialogComplete = onComplete;
        currentLines.Clear();

        foreach (var line in sequence.lines)
        {
            currentLines.Enqueue(line);
        }

        if (chapterBannerObj != null && chapterTitleText != null)
        {
            bool hasTitle = !string.IsNullOrEmpty(sequence.chapterTitle);
            chapterBannerObj.SetActive(hasTitle);
            if (hasTitle) chapterTitleText.text = sequence.chapterTitle;
        }

        dialogOverlay.SetActive(true);
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayBGM(SoundManager.BGMType.Story);
        }
        DisplayNextLine();
    }

    public void OnNextClicked()
    {
        if (!IsDialogActive) return;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();

        if (isTyping)
        {
            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            if (messageText != null) messageText.text = currentFullText;
            isTyping = false;
        }
        else
        {
            DisplayNextLine();
        }
    }

    private void DisplayNextLine()
    {
        if (currentLines.Count == 0)
        {
            EndDialog();
            return;
        }

        DialogLine line = currentLines.Dequeue();
        if (speakerText != null) speakerText.text = line.speaker;
        currentFullText = line.message;

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        typingCoroutine = StartCoroutine(TypeLineRoutine(currentFullText));
    }

    private IEnumerator TypeLineRoutine(string text)
    {
        isTyping = true;
        if (messageText != null) messageText.text = "";

        foreach (char c in text)
        {
            if (messageText != null) messageText.text += c;
            yield return new WaitForSeconds(typeSpeed);
        }

        isTyping = false;
    }

    public void SkipDialog()
    {
        if (!IsDialogActive) return;
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        isTyping = false;
        currentLines.Clear();
        EndDialog();
    }

    private void EndDialog()
    {
        IsDialogActive = false;
        if (dialogOverlay != null) dialogOverlay.SetActive(false);

        Action callback = onDialogComplete;
        onDialogComplete = null;
        callback?.Invoke();
    }

    private void PolishDialogLayout()
    {
        if (dialogOverlay == null) return;

        Image overlayImg = dialogOverlay.GetComponent<Image>();
        if (overlayImg != null)
        {
            overlayImg.color = new Color(0f, 0f, 0f, 0.74f);
        }

        if (chapterBannerObj != null)
        {
            RectTransform cbRect = chapterBannerObj.GetComponent<RectTransform>();
            if (cbRect != null)
            {
                cbRect.anchorMin = new Vector2(0.04f, 0.76f);
                cbRect.anchorMax = new Vector2(0.96f, 0.835f);
                cbRect.offsetMin = Vector2.zero;
                cbRect.offsetMax = Vector2.zero;
            }
        }

        Transform boxBorder = dialogOverlay.transform.Find("DialogBoxBorder");
        if (boxBorder != null)
        {
            RectTransform boxRect = boxBorder.GetComponent<RectTransform>();
            if (boxRect != null)
            {
                boxRect.anchorMin = new Vector2(0.03f, 0.02f);
                boxRect.anchorMax = new Vector2(0.97f, 0.34f);
                boxRect.offsetMin = Vector2.zero;
                boxRect.offsetMax = Vector2.zero;
            }

            if (skipButton != null)
            {
                TextMeshProUGUI skipTxt = skipButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (skipTxt != null) skipTxt.text = "건너뛰기 >>";
            }

            Transform promptTrans = boxBorder.Find("TouchPrompt");
            if (promptTrans == null)
            {
                foreach (TextMeshProUGUI t in boxBorder.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    if (t.text != null && t.text.Contains("Touch"))
                    {
                        t.text = "터치하여 계속 ▼";
                        break;
                    }
                }
            }
            else
            {
                TextMeshProUGUI pTmp = promptTrans.GetComponent<TextMeshProUGUI>();
                if (pTmp != null) pTmp.text = "터치하여 계속 ▼";
            }

            if (boxBorder.Find("OpaqueBacking") == null)
            {
                GameObject backing = new GameObject("OpaqueBacking", typeof(RectTransform), typeof(Image));
                backing.transform.SetParent(boxBorder, false);
                backing.transform.SetAsFirstSibling();
                RectTransform bRect = backing.GetComponent<RectTransform>();
                bRect.anchorMin = new Vector2(0.01f, 0.02f);
                bRect.anchorMax = new Vector2(0.99f, 0.98f);
                bRect.offsetMin = Vector2.zero;
                bRect.offsetMax = Vector2.zero;
                Image bImg = backing.GetComponent<Image>();
                bImg.color = new Color(0.06f, 0.05f, 0.08f, 0.97f);
                bImg.raycastTarget = false;
            }
        }
    }

    public List<StorySequence> GetUnlockedStories()
    {
        List<StorySequence> list = new List<StorySequence>();
        int seenStage = (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
            ? DataManager.Instance.CurrentData.lastSeenStoryStage
            : 0;
        bool seenFinalIntro = (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
            && DataManager.Instance.CurrentData.seenFinalBossIntro;
        int maxUnlocked = (DataManager.Instance != null && DataManager.Instance.CurrentData != null)
            ? DataManager.Instance.CurrentData.maxUnlockedStage
            : 0;

        foreach (var seq in stageStories)
        {
            if (seq != null && seq.triggerStageIndex <= Mathf.Max(0, seenStage))
            {
                list.Add(seq);
            }
        }
        if (seenFinalIntro && finalBossIntroSequence != null)
        {
            list.Add(finalBossIntroSequence);
        }
        if (maxUnlocked >= 50 && finalBossDefeatedSequence != null)
        {
            list.Add(finalBossDefeatedSequence);
        }
        return list;
    }

    private GameObject storyReplayOverlay;

    public void OpenStoryReplayPopup()
    {
        if (dialogOverlay == null) return;
        Transform parentCanvas = dialogOverlay.transform.parent;
        if (parentCanvas == null) return;

        if (storyReplayOverlay != null)
        {
            Destroy(storyReplayOverlay);
            storyReplayOverlay = null;
        }

        storyReplayOverlay = new GameObject("StoryReplayOverlay", typeof(RectTransform), typeof(Image));
        storyReplayOverlay.transform.SetParent(parentCanvas, false);
        storyReplayOverlay.transform.SetAsLastSibling();

        RectTransform oRect = storyReplayOverlay.GetComponent<RectTransform>();
        oRect.anchorMin = Vector2.zero;
        oRect.anchorMax = Vector2.one;
        oRect.offsetMin = Vector2.zero;
        oRect.offsetMax = Vector2.zero;
        storyReplayOverlay.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.80f);

        GameObject win = new GameObject("Window", typeof(RectTransform), typeof(Image));
        win.transform.SetParent(storyReplayOverlay.transform, false);
        RectTransform wRect = win.GetComponent<RectTransform>();
        wRect.anchorMin = new Vector2(0.08f, 0.14f);
        wRect.anchorMax = new Vector2(0.92f, 0.86f);
        wRect.offsetMin = Vector2.zero;
        wRect.offsetMax = Vector2.zero;
        win.GetComponent<Image>().color = new Color(0.09f, 0.08f, 0.11f, 0.98f);

        TMP_FontAsset font = messageText != null ? messageText.font : null;

        GameObject headerObj = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
        headerObj.transform.SetParent(win.transform, false);
        RectTransform hRect = headerObj.GetComponent<RectTransform>();
        hRect.anchorMin = new Vector2(0.05f, 0.88f);
        hRect.anchorMax = new Vector2(0.95f, 0.97f);
        hRect.offsetMin = Vector2.zero;
        hRect.offsetMax = Vector2.zero;
        TextMeshProUGUI hTmp = headerObj.GetComponent<TextMeshProUGUI>();
        if (font != null) hTmp.font = font;
        hTmp.text = "스토리 회상";
        hTmp.alignment = TextAlignmentOptions.Center;
        hTmp.fontSize = 30f;
        hTmp.fontStyle = FontStyles.Bold;
        hTmp.color = new Color(1f, 0.90f, 0.55f, 1f);

        GameObject scrollObj = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(RectMask2D));
        scrollObj.transform.SetParent(win.transform, false);
        RectTransform sRect = scrollObj.GetComponent<RectTransform>();
        sRect.anchorMin = new Vector2(0.05f, 0.14f);
        sRect.anchorMax = new Vector2(0.95f, 0.86f);
        sRect.offsetMin = Vector2.zero;
        sRect.offsetMax = Vector2.zero;
        scrollObj.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.07f, 0.9f);

        GameObject contentObj = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contentObj.transform.SetParent(scrollObj.transform, false);
        RectTransform cRect = contentObj.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.offsetMin = Vector2.zero;
        cRect.offsetMax = Vector2.zero;

        VerticalLayoutGroup vlg = contentObj.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.spacing = 12f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = contentObj.GetComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
        sr.content = cRect;
        sr.viewport = sRect;
        sr.horizontal = false;
        sr.vertical = true;

        List<StorySequence> unlocked = GetUnlockedStories();
        foreach (StorySequence seq in unlocked)
        {
            StorySequence captured = seq;
            GameObject itemObj = new GameObject("StoryItem", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            itemObj.transform.SetParent(contentObj.transform, false);
            itemObj.GetComponent<LayoutElement>().minHeight = 72f;
            itemObj.GetComponent<Image>().color = new Color(0.32f, 0.12f, 0.14f, 0.95f);

            GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtObj.transform.SetParent(itemObj.transform, false);
            RectTransform tRect = txtObj.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.04f, 0.08f);
            tRect.anchorMax = new Vector2(0.96f, 0.92f);
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;
            TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            string stageLabel = captured.triggerStageIndex < 50 ? $"Stage {captured.triggerStageIndex + 1}" : "Clear";
            tmp.text = $"<color=#FFD266>[{stageLabel}]</color> {captured.chapterTitle}";
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = 16f;
            tmp.fontSizeMax = 24f;
            tmp.color = Color.white;
            tmp.raycastTarget = false;

            itemObj.GetComponent<Button>().onClick.AddListener(() =>
            {
                if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
                CloseStoryReplayPopup();
                StartSequence(captured, null);
            });
        }

        GameObject closeObj = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
        closeObj.transform.SetParent(win.transform, false);
        RectTransform clRect = closeObj.GetComponent<RectTransform>();
        clRect.anchorMin = new Vector2(0.28f, 0.03f);
        clRect.anchorMax = new Vector2(0.72f, 0.11f);
        clRect.offsetMin = Vector2.zero;
        clRect.offsetMax = Vector2.zero;
        closeObj.GetComponent<Image>().color = new Color(0.22f, 0.20f, 0.26f, 1f);

        GameObject clTxtObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        clTxtObj.transform.SetParent(closeObj.transform, false);
        RectTransform cltRect = clTxtObj.GetComponent<RectTransform>();
        cltRect.anchorMin = Vector2.zero;
        cltRect.anchorMax = Vector2.one;
        cltRect.offsetMin = Vector2.zero;
        cltRect.offsetMax = Vector2.zero;
        TextMeshProUGUI clTmp = clTxtObj.GetComponent<TextMeshProUGUI>();
        if (font != null) clTmp.font = font;
        clTmp.text = "닫기";
        clTmp.alignment = TextAlignmentOptions.Center;
        clTmp.fontSize = 24f;
        clTmp.color = Color.white;
        clTmp.raycastTarget = false;

        closeObj.GetComponent<Button>().onClick.AddListener(() =>
        {
            if (SoundManager.Instance != null) SoundManager.Instance.PlayUIClick();
            CloseStoryReplayPopup();
        });
    }

    public void CloseStoryReplayPopup()
    {
        if (storyReplayOverlay != null)
        {
            Destroy(storyReplayOverlay);
            storyReplayOverlay = null;
        }
    }
}
