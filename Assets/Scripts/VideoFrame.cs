using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
//비디오 플레이어 기능을 사용하기 위한 네임스페이스
//비디오 플레이어 컴포넌트를 제어하자
public class VideoFrame : MonoBehaviour

{
    //비디오 플레이어 컴포넌트
    VideoPlayer vp;
    void Start()
    {
        //현재 오브젝트의 비디오 플레이어 컴포넌트 정보를 가지고 온다
        vp=GetComponent<VideoPlayer>();
        //자동 재생되는것을 막는다
        vp.Stop(); //비디오 프레임에 있는 비디오플레이어 컴포넌트 스탑이라는 기능을 소환
    }

    void Update()
    {
        //S를 누르면 정지해라
        if(Input.GetKeyDown(KeyCode.S))
        {
            vp.Stop();
        }
        //스페이스 바를 눌렀을 때 재생 또는 일시 정지해라
        if(Input.GetKeyDown("space"))
        {
            //현재 비디오 플레이어가 플레이 상태인지 확인해라
            if(vp.isPlaying)
            {
                //플레이 중이라면 일시 정지해라
                vp.Pause();
            }
            else
            {
                //그렇지 않다면 (일시 정지 중 또는 멈춤 ) 플레이하라
                vp.Play();
            }
        }
    }

    public void CheckVideoFrame(bool cheker)
    {
        if(cheker)
        {
            if(!vp.isPlaying)
            {
                vp.Play();
            }
        }else
        {
            vp.Stop();
        }
    }
}
