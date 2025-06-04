using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("#BGM")]
    public AudioClip bgmClip;
    public float bgmVolume;
    AudioSource bgmPlayer;
    [Header("#SFX")]
    public AudioClip[] sfxClips;
    public float sfxVolume;
    public int channels;
    public AudioSource[] sfxPlayers;
    int channelIndex;
    public enum Sfx{button, jumpCharge, jump, col, getCombo, getSeed, down, dead, gameOver}

    //UI image
    public Image muteImage;
    public Sprite[] muteSprite;//0 : mute 1 : unmute
    public void Awake()
    {
        Instance = this;
        Init();
    }

    void Init()
    {
        //배경음 플레이어 초기화
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.parent = transform;
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.clip = bgmClip;

        //효과음 플레이어 초기화
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayers = new AudioSource[channels];

        for(int index = 0; index < sfxPlayers.Length; index++){
            sfxPlayers[index] = sfxObject.AddComponent<AudioSource>();
            sfxPlayers[index].playOnAwake = false;
            sfxPlayers[index].volume = sfxVolume;
        }
    }
    public void PlayBgm(bool isPlay)
    {
        if(isPlay){
        bgmPlayer.time = 0f; // 재생 위치를 0초로 초기화
        bgmPlayer.Play();
        }else{
        bgmPlayer.Stop();
        }
    }
    public void PauseBgm(bool pause)
    {
        if(pause){
        bgmPlayer.Pause();
        }else{
        bgmPlayer.Play();
        }
    }
    public void PlaySfx(Sfx sfx)
    {
        PlaySfx(sfx, 0.1f); // 기본 볼륨을 1.0f로 설정
    }

    public void PlaySfx(Sfx sfx, float volume)
    {
        for(int index = 0;index < sfxPlayers.Length; index++){
        int loopIndex = (index + channelIndex) % sfxPlayers.Length;

            if(sfxPlayers[loopIndex].isPlaying)
            continue;
            channelIndex = loopIndex;
            sfxPlayers[loopIndex].clip = sfxClips[(int)sfx];
            sfxPlayers[loopIndex].Play();
            break;
        }
    }

    private bool soundOffTogle = false;
    public void SoundButtonInPuase()
    {
        //일시정지 중 사운드 버튼 토글,
        if(soundOffTogle == false){
            AllMute();
            soundOffTogle = true;
        }else{
            Unmute();
            soundOffTogle = false;
        }
    }
    public void AllMute()
    {
        bgmPlayer.mute = true;
        for(int index = 0; index < sfxPlayers.Length; index++){
            sfxPlayers[index].mute = true;
        }
        muteImage.sprite = muteSprite[0];
    }
    public void Unmute()
    {
        bgmPlayer.mute = false;
        for(int index = 0; index < sfxPlayers.Length; index++){
            sfxPlayers[index].mute = false;
        }
        muteImage.sprite = muteSprite[1];
    }
}
