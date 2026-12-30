using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Starborn.InputSystem;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Rabbyte.Gyotoku;
using Starborn.SecuritySmash;
using UnityEngine.Rendering.Universal;

namespace Starborn.SecuritySmash
{
    public class SecuritySmash : Minigame
    {
        [Header("Security Smash")]
        public PixieBatter pixie;
        public Vector2 pixiePosition => pixie.transform.position;
        public GameObject postProcessingController;
        public float endPoint = -2.5f;
        [Header("Droid")]
        public Transform robotParent;
        [InspectorName("POTS Prefab")]
        public GameObject potsPrefab;
        public GameObject ezePrefab;
        public GameObject thalPrefab;
        protected List<SecurityDroid> securityDroids = new List<SecurityDroid>();
        public void AddSecurityDroid(SecurityDroid droid){
            droid.Id = securityDroids.Count;
            securityDroids.Add(droid);
        }
        public List<SecurityDroid> GetSecurityDroids => securityDroids;
        public POTS tutorialPOTS;
        public EZE tutorialEZE;
        public THAL tutorialTHAL;
        protected int hits = 0;
        public void AddHits() => hits++;
        [Header("Materials")]
        public Material pixieMaterialLit;
        public Material pixieMaterialUnlit;
        public Material pixieEyeMaterialLit;
        public Material pixieEyeMaterialUnlit;
        public Material robotMaterialLit;
        public Material robotMaterialUnlit;
        public Material robotEyeMaterialLit;
        public Material robotEyeMaterialUnlit;
        public Material bgMaterialLit;
        public Material bgMaterialUnlit;

        [Header("Color")]
        public Image flash;
        public Color slashColorOriginal = Color.white;
        protected Color slashColor;
        public Transform slashBox;
        public Color neutralEyeColor;
        public Color lightEyeColor;
        public Color darkEyeColor;
        public Color singleEyeColor;
        protected List<SpriteRenderer> slashes = new List<SpriteRenderer>();

        [System.Serializable]
        public class SSLightEffect
        {
            public Light2D light;
            public float startIntensity;
            public float endIntensity;

            public float GetLightIntensity() => light.intensity;
            public void SetLightIntensity(float i) => light.intensity = i;
        }
        [Header("Lights")]
        public SSLightEffect alarmLight;
        public SSLightEffect alarmCenterLight;

        [HideInInspector]
        public bool alarmOn;

        #region Material Management
        protected Dictionary<SpriteRenderer, Material> originalMaterials = new Dictionary<SpriteRenderer, Material>();
        protected List<SpriteRenderer> pixieMaterials = new List<SpriteRenderer>();
        protected List<SpriteRenderer> eyeMaterials = new List<SpriteRenderer>();
        protected List<SpriteRenderer> bgMaterials = new List<SpriteRenderer>();
        #endregion
        protected bool colorMode = false;
        public override void Awake()
        {
            base.Awake();
            slashColor = slashColorOriginal;
        }
        public override void Start()
        {
            OnStepChange += (i) =>
            {
                pixie.IdleBounce(i);
                foreach (THAL bot in FindObjectsOfType<THAL>())
                {
                    bot.IdleBounce(i);
                }

                if(i % 4 == 0)
                {
                    if(alarmOn)
                    {
                        alarmLight.SetLightIntensity(alarmLight.startIntensity);
                        alarmCenterLight.SetLightIntensity(alarmCenterLight.startIntensity);
                    }
                }

            };

            if (slashBox != null)
            {
                foreach (Transform child in slashBox.GetComponentsInChildren<Transform>(true))
                {
                    if (child.GetComponent<SpriteRenderer>() != null)
                    {
                        slashes.Add(child.GetComponent<SpriteRenderer>());
                    }
                }
            }

            base.Start();
        }
        bool canClick;
        public override void onA(InputAction.CallbackContext context)
        {
            base.onA(context);
            if (paused) return;
            if (autoPlay) return;
            if (!canClick) return;
            pixie.Swing();
        }

        public override void Update()
        {
            base.Update();
        }

        public void LateUpdate()
        {
            ChangeEffectColor(slashColor);
                alarmLight.SetLightIntensity(
                    Mathf.Clamp(
                    Mathf.Lerp(alarmLight.GetLightIntensity(), alarmLight.endIntensity - 0.5f, Time.deltaTime/Conductor.instance.crochet), 
                        alarmLight.endIntensity, alarmLight.startIntensity));
                alarmCenterLight.SetLightIntensity(
                    Mathf.Clamp(
                    Mathf.Lerp(alarmCenterLight.GetLightIntensity(), alarmCenterLight.endIntensity - 0.5f, Time.deltaTime/Conductor.instance.crochet),
                        alarmCenterLight.endIntensity, alarmCenterLight.startIntensity));
        }

        public void ChangeEffectColor(Color color)
        {
            foreach (SpriteRenderer slash in slashes)
                slash.color = new Color(color.r, color.g, color.b, slash.color.a);
            foreach (SecurityDroid bot in FindObjectsOfType<SecurityDroid>())
            {
                //Only the robots that have been called out/activated will have their color changed
                if (bot.activate && colorMode)
                    bot.color = color;
            }
        }

        // public override void onDown(InputAction.CallbackContext context)
        // {
        //     base.onDown(context);
        //     pixie.isStatic = !pixie.isStatic;
        //     pixie.Idle();
        // }

        public override void AdditionalSongSetup(string tag = "")
        {
            base.AdditionalSongSetup(tag);
            if (tag == "small")
            {
                amountJudger = () => hits;
                canClick = true;
                OnSongStart += () =>
                {
                    if(tutorialPOTS != null)
                        tutorialPOTS.SetinMotion(true);
                };
            }
        }

        public override void TutorialOnComplete(int amount, string tag = "")
        {
            OnSongStart = null;
            canClick = true;
            base.TutorialOnComplete(amount, tag);
            if(tag == "small")
            {
                hasCompleted = delegate ()
                {
                    return hits >= amount;
                };
            }
        }

        public override void TutorialReset()
        {
            base.TutorialReset();
            tagName = "";
            hits = 0;
            canClick = false;
            hasCompleted = null;
            if(pixie != null)
                pixie.isStatic = false;
        }

        public override void StartSong()
        {
            //Remove previous security droids
            foreach (SecurityDroid droid in securityDroids)
                Destroy(droid.gameObject);
            securityDroids.Clear();

            base.StartSong();
            OnSongStart += () =>
            {
                foreach (POTS bot in FindObjectsOfType<POTS>())
                {
                    if(bot == tutorialPOTS) continue;
                    bot.SetinMotion(true);
                }

                foreach (THAL bot in FindObjectsOfType<THAL>())
                {
                    if(bot == tutorialTHAL) continue;
                    bot.SetinMotion(true);
                }

                // SetSpecialColor(Color.black, Color.white, Color.black);
            };
            pixie.bpmSpeed = Conductor.instance.songBpm;
            canClick = true;
            int a = 0;
            int seed = (int)System.DateTime.UtcNow.Ticks;
            var random = new System.Random(seed + a++);
            foreach (EZE eze in FindObjectsOfType<EZE>())
            {
                // var random = new System.Random(seed + a++);
                eze.transform.position = new Vector3((float)(random.NextDouble() * (1f - -1f) - 1f), 10f, eze.transform.position.z);
                // Debug.Log((float)(random.NextDouble() * (2 - 0) + 0));
                // Debug.Log(eze.transform.position.x);
                eze.MapOutXDestination(pixie.transform.position.x);
            }

            SpriteRenderer[] allRenderers = FindObjectsOfType<SpriteRenderer>(true);
            foreach (SpriteRenderer renderer in allRenderers)
            {
                if (MaterialCompare(renderer, pixieMaterialLit) || MaterialCompare(renderer, pixieMaterialUnlit))
                {
                    originalMaterials.Add(renderer, renderer.material);
                    pixieMaterials.Add(renderer);
                }
                if (MaterialCompare(renderer, robotMaterialLit) || MaterialCompare(renderer, robotMaterialUnlit))
                {
                    originalMaterials.Add(renderer, renderer.material);
                    pixieMaterials.Add(renderer);
                }
                if (MaterialCompare(renderer, pixieEyeMaterialLit) || MaterialCompare(renderer, pixieEyeMaterialUnlit) || MaterialCompare(renderer, robotEyeMaterialLit) || MaterialCompare(renderer, robotEyeMaterialUnlit))
                {
                    originalMaterials.Add(renderer, renderer.material);
                    eyeMaterials.Add(renderer);
                }
                if (MaterialCompare(renderer, bgMaterialLit) || MaterialCompare(renderer, bgMaterialUnlit))
                {
                    originalMaterials.Add(renderer, renderer.material);
                    bgMaterials.Add(renderer);
                }
            }
        }

        public void SetSpecialColor(Color pixieColor, Color bgColor, Color slashColor)
        {
            colorMode = true;
            foreach (SpriteRenderer renderer in pixieMaterials)
            {
                if (MaterialCompare(renderer, pixieMaterialLit))
                {
                    renderer.material = bgMaterialUnlit;
                }
                renderer.material.SetFloat("_Activate", 1f);
                renderer.material.SetColor("_Color", pixieColor);
            }

            foreach (SpriteRenderer renderer in bgMaterials)
            {
                if (MaterialCompare(renderer, bgMaterialLit))
                {
                    renderer.material = bgMaterialUnlit;
                }
                renderer.material.SetFloat("_Activate", 1f);
                renderer.material.SetColor("_Color", bgColor);
            }

            foreach (SpriteRenderer renderer in eyeMaterials)
            {
                if (MaterialCompare(renderer, pixieEyeMaterialLit))
                {
                    renderer.material = pixieEyeMaterialUnlit;
                }
                else if (MaterialCompare(renderer, robotEyeMaterialLit) && robotEyeMaterialUnlit != null)
                {
                    renderer.material = robotEyeMaterialUnlit;
                }

                renderer.material.SetFloat("_Activate", 1f);
            }

            if (postProcessingController != null && postProcessingController.activeInHierarchy)
            {
                postProcessingController.SetActive(false);
            }

            this.slashColor = slashColor;
        }

        public void ResetColors()
        {
            colorMode = false;
            foreach (SpriteRenderer renderer in pixieMaterials)
            {
                renderer.material.SetFloat("_Activate", 0f);
            }

            foreach (SpriteRenderer renderer in bgMaterials)
            {
                renderer.material.SetFloat("_Activate", 0f);
            }

            foreach (SpriteRenderer renderer in eyeMaterials)
            {
                renderer.material.SetFloat("_Activate", 0f);
            }

            foreach (SpriteRenderer renderer in originalMaterials.Keys)
            {
                renderer.material = originalMaterials[renderer];
            }

            if (postProcessingController != null && !postProcessingController.activeInHierarchy)
            {
                postProcessingController.SetActive(true);
            }

            slashColor = slashColorOriginal;
        }

        bool MaterialCompare(Renderer a, Material b)
        {
            return b != null && MiscUtils.CompareMaterials(a, b);
        }
    }



    public class ActivateIdleAnimation : RhythmEvent
    {
        public SecuritySmash game;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
        }
        public ActivateIdleAnimation()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{
                    game.pixie.isStatic = !game.pixie.isStatic;
                    game.pixie.Idle();

                    }, 0f),
            };
        }
    }

    public class ActivateAlarmLight : RhythmEvent
    {
        public SecuritySmash game;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
        }
        public ActivateAlarmLight()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{
                    game.alarmOn = !game.alarmOn;
                }, 0f),
            };
        }
    }

    public class SmallDrone : RhythmEvent
    {
        public static int counter = 0;
        public SecuritySmash game;
        public POTS pOTS;
        public bool canHeal = false;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
            pOTS = GameObject.Instantiate(game.potsPrefab, game.robotParent).GetComponent<POTS>();
            pOTS.name = "POTS_" + counter++;
            pOTS.transform.parent = game.robotParent;
            pOTS.SetSpeed(Conductor.instance.songBpm);
            pOTS.SetParameters(75f, Conductor.instance.crochet);
            game.AddSecurityDroid(pOTS);

            // pOTS.SetRhythmSpeed(Conductor.instance.crochet);
            // pOTS.DefaultSet();
            timeCallback += (value) =>
            {
                // pOTS.totalSpeed;
                float x = game.pixiePosition.x + ((value + Conductor.instance.crochet * 1.5f) * pOTS.totalSpeed);
                pOTS.SetPosition(x);
                // pOTS.transform.position = new Vector3(x, y * 2, pOTS.transform.position.z);

                pOTS.direction = (game.pixiePosition - pOTS.position).normalized;
            };
        }
        public SmallDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{
                    pOTS.CallOut();
                    pOTS.activate = true;
                    pOTS.SetFinalSpeed(pOTS.speed * 4);
                    game.pixie.canSwing = true;
                }, 1f),
                new CallForAction(()=>{ if(game.autoPlay) game.pixie.Swing(); }, 2f, RhythmInputs.A, 1f, 1f, delegate(){
                    if(canHeal) MinigameManager.instance.AddALife(1);
                    pOTS.SuccessfulHit();
                    if(!game.autoPlay)
                        InputCheck.ControllerVibration(0.05f, 0.05f, Conductor.instance.crochet * 0.25f);
                    LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.25f, 0.25f);
                }, (bool early) =>
                {
                    pOTS.Half();
                },
                () =>
                {
                    game.pixie.Hurt();
                    pOTS.activate = false;
                }
                ),
            };
        }
    }

    public class QuickDrone : RhythmEvent
    {
        public SecuritySmash game;
        public EZE eze;
        public bool canHeal = false;
        protected CallForAction secondSwing;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
            eze = GameObject.Instantiate(game.ezePrefab, game.robotParent).GetComponent<EZE>();
            eze.transform.parent = game.robotParent;
            eze.transform.position = new Vector3(eze.transform.position.x, 8.5f, eze.transform.position.z);
            eze.SetSpeed(Conductor.instance.songBpm);
            game.AddSecurityDroid(eze);
            secondSwing = new CallForAction(() =>
            {
                if (game.autoPlay) game.pixie.Swing();
            }, 2f, RhythmInputs.A, 0.5f, 0.5f, delegate ()
            {
                eze.SuccessfulHit();
                if (eze.Hits == 2)
                {
                    if (canHeal) MinigameManager.instance.AddALife(1);
                    if (!game.autoPlay)
                        InputCheck.ControllerVibration(0.05f, 0.05f, Conductor.instance.crochet * 0.25f);
                    LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.25f, 0.25f);
                }
                // eze.Half();
            }, (bool early) =>
            {
                eze.Half();
            },
            () =>
            {
                game.pixie.Hurt();
                eze.activate = false;
            });
        }
        public QuickDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ eze.FallFromTheSky(Conductor.instance.crochet * 0.25f); }, 0f),
                new CallForAction(()=>{
                    /*Sound cue*/ 
                    eze.Launch(Conductor.instance.crochet * 2f, game.pixie.transform.position.y + 3);
                    game.pixie.canSwing = true;},
                1f),
                new CallForAction(()=>{
                    if(game.autoPlay) game.pixie.Swing();
                    }, 1.5f, RhythmInputs.A, 0.5f, 0.5f, delegate ()
                {
                    eze.SuccessfulHit();
                    LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.125f, 0.125f);
                    // eze.Half();
                    eze.AttackSprite(Conductor.instance.crochet * 0.25f);

                }, (bool early) =>
                {
                    eze.Half();
                    eze.AttackSprite(Conductor.instance.crochet * 0.25f);
                }, delegate ()
                {
                    game.pixie.Hurt();
                    //Because there are only two inputs, then the second one is turned off if the player misses the first one
                    inputDisplay[inputDisplay.Count - 1].TurnOff();
                    eze.activate = false;
                }),
                secondSwing,
            };
        }
    }

    public class BigDrone : RhythmEvent
    {
        public SecuritySmash game;
        public bool canHeal = false;
        public THAL tHAL;
        public CallForAction secondSwing;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
            tHAL = GameObject.Instantiate(game.thalPrefab, game.robotParent).GetComponent<THAL>();
            tHAL.transform.parent = game.robotParent;
            tHAL.SetSpeed(Conductor.instance.songBpm);
            tHAL.SetParameters(200f, Conductor.instance.crochet);
            game.AddSecurityDroid(tHAL);
            timeCallback += (value) =>
            {
                float x = game.pixiePosition.x + ((value + Conductor.instance.crochet * 1.5f) * tHAL.totalSpeed);
                tHAL.SetPosition(x, -3);
            };

            secondSwing = new CallForAction(() => { if (game.autoPlay) game.pixie.Swing(); }, 3f, RhythmInputs.A, 1f, 1f, delegate ()
                {
                    tHAL.SuccessfulHit();
                    if (tHAL.Hits == 2)
                    {
                        if (canHeal) MinigameManager.instance.AddALife(1);
                        if (!game.autoPlay)
                            InputCheck.ControllerVibration(0.05f, 0.05f, Conductor.instance.crochet * 0.25f);
                        LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.25f, 0.25f);
                    }
                }, (bool early) =>
                {
                    tHAL.Half();
                }, delegate ()
                {
                    game.pixie.Hurt();
                    tHAL.activate = false;
                    // tHAL.Attack(Conductor.instance.crochet * 0.75f, Conductor.instance.crochet * 1.25f);
                });

        }
        public BigDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ /*Sound cue*/ 
                
                // tHAL.SetFinalSpeed(0);
                
                }, 0f),
                new CallForAction(()=>{ /*Sound cue*/ 
                tHAL.CallOut();
                tHAL.activate = true;
                // tHAL.SetFinalSpeed(tHAL.speed * 5);
                game.pixie.canSwing = true;

                }, 1f),
                new CallForAction(()=>{
                    if(game.autoPlay) game.pixie.Swing();
                    game.pixie.thalBots = true;

                    }, 2f, RhythmInputs.A, 1f, 1f, delegate ()
                {
                    tHAL.SuccessfulHit();
                    LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.125f, 0.125f);
                    tHAL.Attack(Conductor.instance.crochet * 0.75f, Conductor.instance.crochet * 1.25f);
                    // tHAL.Half();
                    // tHAL.Attack(Conductor.instance.crochet * 0.75f, Conductor.instance.crochet * 1.25f, true, Conductor.instance.crochet * 0.375f);
                }, (bool early) =>
                {
                    tHAL.Half();
                    tHAL.Attack(Conductor.instance.crochet * 0.75f, Conductor.instance.crochet * 1.25f, true, Conductor.instance.crochet * 0.375f);
                }, delegate ()
                {
                    game.pixie.Hurt();
                    tHAL.activate = false;
                    inputDisplay[inputDisplay.Count - 1].TurnOff();
                }),
                secondSwing

            };
        }
    }

    public class SmallDroneHeal : SmallDrone
    {
        public override void SetUp()
        {
            base.SetUp();
            pOTS.EyeColorChange(game.neutralEyeColor, game.lightEyeColor, game.darkEyeColor, game.singleEyeColor);
            canHeal = true;
        }
    }

    public class QuickDroneHeal : QuickDrone
    {
        public override void SetUp()
        {
            base.SetUp();
            eze.EyeColorChange(game.neutralEyeColor, game.lightEyeColor, game.darkEyeColor, game.singleEyeColor);
            canHeal = true;
        }
    }

    public class BigDroneHeal : BigDrone
    {
        public override void SetUp()
        {
            base.SetUp();
            tHAL.EyeColorChange(game.neutralEyeColor, game.lightEyeColor, game.darkEyeColor, game.singleEyeColor);
            canHeal = true;
        }
    }

    public class Pattern1 : ColorChange
    {
        public Pattern1() : base(Color.white, Color.black, Color.white)
        {

        }
    }

    public class Pattern2 : ColorChange
    {
        public Pattern2() : base(Color.black, Color.white, Color.black)
        {

        }
    }

    public class ResetColorChange : RhythmEvent
    {
        public SecuritySmash game;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
        }

        public ResetColorChange()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(game.ResetColors, 1f)
            };
        }
    }

    public class SSFlash : RhythmEvent
    {
        public SecuritySmash game;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
        }
        public SSFlash()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(delegate ()
                {
                    game.ResetColors();
                    if(game.flash != null)
                    {
                        game.flash.gameObject.SetActive(true);
                        TweenManager.AlphaTween(game.flash.gameObject, 1f, 0f, Conductor.instance.crochet, Eases.EaseOutCubic, delegate ()
                        {
                            game.flash.gameObject.SetActive(false);
                        });
                    }
                }, 1f)
            };
        }
    }

    public class TutorialSmallDrone : RhythmEvent
    {
        public SecuritySmash game;
        public POTS bot;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
            bot = game.tutorialPOTS;

            if(!bot.pathHasBeenRecorded)
            {
                bot.SetSpeed(Conductor.instance.songBpm);
                bot.SetParameters(75f, Conductor.instance.crochet);
                // game.AddSecurityDroid(pOTS);

                // pOTS.SetRhythmSpeed(Conductor.instance.crochet);
                // pOTS.DefaultSet();
                Debug.Log(Conductor.instance.isPlaying);
                timeCallback += (value) =>
                {
                    // pOTS.totalSpeed;
                    float x = game.pixiePosition.x + ((value + Conductor.instance.crochet * -16.5f) * bot.totalSpeed);
                    Debug.Log(x);
                    bot.SetPosition(x);
                    // pOTS.transform.position = new Vector3(x, y * 2, pOTS.transform.position.z);

                    bot.direction = (game.pixiePosition - bot.position).normalized;
                };   
            }
        }

        public TutorialSmallDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>
                {
                    if(!bot.pathHasBeenRecorded)
                    {
                        game.pixie.isStatic = true;
                        game.pixie.Idle();
                    }
                }, 1f),
                new CallForAction(() =>
                {
                    if(!bot.pathHasBeenRecorded)
                    {
                        bot.RecordPath();
                    }
                    else
                    {
                        bot.Reassemble();
                    }
                },
                3f),
                new CallForAction(()=>{
                    bot.CallOut();
                    bot.activate = true;
                    bot.SetFinalSpeed(bot.speed * 4);
                    game.pixie.canSwing = true;
                }, 7f),
                new CallForAction(()=>{ if(game.autoPlay) game.pixie.Swing(); }, 8f, RhythmInputs.A, 1f, 1f, delegate(){
                    bot.SuccessfulHit();
                    if(!game.autoPlay)
                        InputCheck.ControllerVibration(0.05f, 0.05f, Conductor.instance.crochet * 0.25f);
                    LuaMethods.ShakeCamera(Conductor.instance.crochet * 0.25f, 0.25f);
                    game.AddHits();
                }, (bool early) =>
                {
                    bot.Half();
                },
                () =>
                {
                    game.pixie.Hurt();
                    bot.activate = false;
                }
                ),
            };
        }
    }
}

public class ColorChange : RhythmEvent
{
    public SecuritySmash game;
    public override void SetUp()
    {
        base.SetUp();
        game = Object.FindObjectOfType<SecuritySmash>();
    }

    public ColorChange(Color color1, Color color2, Color color3)
    {
        actions = new List<CallForAction>()
        {
            new CallForAction(()=>{ game.SetSpecialColor(color1, color2, color3); }, 1f)
        };
    }
}
