using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Starborn.InputSystem;
using UnityEngine.InputSystem;
using Rabbyte.Gyotoku;

namespace Starborn.SecuritySmash
{
    public class SecuritySmash : Minigame
    {
        [Header("Security Smash")]
        public PixieBatter pixie;
        public Vector2 pixiePosition => pixie.transform.position;
        public GameObject postProcessingController;
        [Header("Droid")]
        public Transform robotParent;
        [InspectorName("POTS Prefab")]
        public GameObject potsPrefab;
        public GameObject ezePrefab;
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
        public Color slashColor = Color.white;
        public Transform slashBox;
        public Color neutralEyeColor;
        public Color lightEyeColor;
        public Color darkEyeColor;
        protected List<SpriteRenderer> slashes = new List<SpriteRenderer>();

        public override void Awake()
        {
            base.Awake();
        }
        public override void Start()
        {
            OnStepChange = pixie.IdleBounce;
            OnSongStart += () =>
            {
                foreach (POTS bot in FindObjectsOfType<POTS>())
                {
                    bot.SetinMotion(true);
                }

                foreach (THAL bot in FindObjectsOfType<THAL>())
                {
                    bot.SetinMotion(true);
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
        }

        public void ChangeEffectColor(Color color)
        {
            foreach (SpriteRenderer slash in slashes)
                slash.color = new Color(color.r, color.g, color.b, slash.color.a);
            // foreach (POTS bot in FindObjectsOfType<POTS>())
            //     bot.color = new Color(color.r, color.g, color.b, bot.color.a);
        }

        // public override void onDown(InputAction.CallbackContext context)
        // {
        //     base.onDown(context);
        //     pixie.isStatic = !pixie.isStatic;
        //     pixie.Idle();
        // }

        public override void StartSong()
        {
            base.StartSong();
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

    public class SmallDrone : RhythmEvent
    {
        public SecuritySmash game;
        public POTS pOTS;
        public bool canHeal = false;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
            pOTS = GameObject.Instantiate(game.potsPrefab, game.robotParent).GetComponent<POTS>();
            pOTS.transform.parent = game.robotParent;
            pOTS.SetSpeed(Conductor.instance.songBpm);

            timeCallback += (value) =>
            {
                float x = game.pixiePosition.x + ((value + Conductor.instance.crochet * 2.5f) * pOTS.speed);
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
                    pOTS.SetFinalSpeed(pOTS.speed * 4);
                    game.pixie.canSwing = true;
                }, 1f),
                new CallForAction(()=>{ if(game.autoPlay) game.pixie.Swing(); }, 2f, RhythmInputs.A, 1f, 1f, delegate(){
                    // if(canHeal) Debug.Log("Heal!");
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

            secondSwing = new CallForAction(() =>
            {
                if (game.autoPlay) game.pixie.Swing();
            }, 2f, RhythmInputs.A, 0.5f, 0.5f, delegate ()
            {
                eze.SuccessfulHit();
                if (eze.Hits == 2)
                {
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
            });
        }
        public QuickDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ eze.FallFromTheSky(Conductor.instance.crochet * 0.25f); }, 0f),
                new CallForAction(()=>{
                    eze.Launch(Conductor.instance.crochet * 2f, game.pixie.transform.position.y + 3);
                    game.pixie.canSwing = true;
                    /*Sound cue*/ },
                1f),
                new CallForAction(()=>{
                    if(game.autoPlay) game.pixie.Swing();
                    }, 1.5f, RhythmInputs.A, 0.5f, 0.5f, delegate ()
                {
                    eze.SuccessfulHit();
                    eze.AttackSprite(Conductor.instance.crochet * 0.25f);
                    // eze.Half();
                    // eze.AttackSprite(Conductor.instance.crochet * 0.25f);
                    
                }, (bool early) =>
                {
                    eze.Half();
                    eze.AttackSprite(Conductor.instance.crochet * 0.25f);
                }, delegate ()
                {
                    game.pixie.Hurt();
                    secondSwing.DisableInput();
                    MinigameManager.instance.inputs.Remove(secondSwing.input);
                    // MinigameManager.instance.events.Remove(secondSwing);
                }),
                secondSwing,
            };
        }
    }

    public class BigDrone : RhythmEvent
    {
        public SecuritySmash game;
        public bool canHeal = false;
        public override void SetUp()
        {
            base.SetUp();
            game = Object.FindObjectOfType<SecuritySmash>();
        }
        public BigDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ /*Sound cue*/ 
                
                game.pixie.thalBots = true; 
                
                }, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 2f, RhythmInputs.A, 1f, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 3f, RhythmInputs.A, 1f, 1f),
            };
        }
    }

    public class SmallDroneHeal : SmallDrone
    {
        public override void SetUp()
        {
            base.SetUp();
            pOTS.EyeColorChange(game.neutralEyeColor, game.lightEyeColor, game.darkEyeColor);
            canHeal = true;
        }
    }

        public class QuickDroneHeal : QuickDrone
    {
        public override void SetUp()
        {
            base.SetUp();
            eze.EyeColorChange(game.neutralEyeColor, game.lightEyeColor, game.darkEyeColor);
            canHeal = true;
        }
    }
}
