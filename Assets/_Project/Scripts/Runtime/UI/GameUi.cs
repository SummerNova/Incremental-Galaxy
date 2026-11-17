using System;
using IncrementalGalaxy.Core.Definitions;
using UnityEngine.UIElements;

namespace IncrementalGalaxy.Runtime.UI
{
    /// <summary>
    /// Every screen of the game, built once and stacked in drawing order: the HUD at the
    /// bottom, full screens above it, and the dialog on top of everything.
    /// </summary>
    public sealed class GameUi
    {
        public GameUi(VisualElement root, SkillTreeDef tree)
        {
            if (root == null)
            {
                throw new ArgumentNullException(nameof(root));
            }

            Floating = new FloatingTextLayer();
            Hud = new HudView();
            Menu = new MainMenuView();
            Slots = new SaveSlotsView();
            Tree = new SkillTreeView(tree);
            Hub = new HubView();
            Summary = new SummaryView();
            Victory = new VictoryView();
            Pause = new PauseView();
            Settings = new SettingsView();
            Guide = new GuideView();
            Tutorial = new TutorialView();
            Dialog = new ConfirmDialog();

            root.Add(Floating);
            root.Add(Hud);
            root.Add(Menu);
            root.Add(Slots);
            root.Add(Tree);
            root.Add(Hub);
            root.Add(Summary);
            root.Add(Victory);
            root.Add(Pause);
            root.Add(Settings);
            root.Add(Guide);
            root.Add(Tutorial);
            root.Add(Dialog);
        }

        public FloatingTextLayer Floating { get; }

        public HudView Hud { get; }

        public MainMenuView Menu { get; }

        public SaveSlotsView Slots { get; }

        public SkillTreeView Tree { get; }

        public HubView Hub { get; }

        public SummaryView Summary { get; }

        public VictoryView Victory { get; }

        public PauseView Pause { get; }

        public SettingsView Settings { get; }

        public GuideView Guide { get; }

        public TutorialView Tutorial { get; }

        public ConfirmDialog Dialog { get; }
    }
}
