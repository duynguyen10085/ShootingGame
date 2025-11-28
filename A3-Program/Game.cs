namespace ShootingGame;

using Microsoft.Xna.Framework; // Needed for Vector2
using TrentCOIS.Tools.Visualization;
using ShootingGame.StarterCode;
using System.Linq;

public class CastleDefender : Visualization
{
    public LinkedList<Wizard> WizardSquad { get; private set; }
    public Queue<Wizard> RecoveryQueue { get; private set; }

    public LinkedList<Goblin> GoblinSquad { get; private set; }
    public LinkedList<Goblin> BackupGoblins { get; private set; }

    public LinkedList<Spell> Spells { get; private set; }
    public Node<Wizard>? ActiveWizard { get; private set; }

    private uint nextSpellTime;
    private Vector2 goblinDirection;
    private uint recoveryFrameCount;

    public CastleDefender()
    {
        WizardSquad = new LinkedList<Wizard>();
        GoblinSquad = new LinkedList<Goblin>();
        BackupGoblins = new LinkedList<Goblin>();
        Spells = new LinkedList<Spell>();
        RecoveryQueue = new Queue<Wizard>();

        // Create Wizards and Goblins
        for (int i = 0; i < 8; i++)
        {
            WizardSquad.AddBack(new Wizard());
            GoblinSquad.AddBack(new Goblin());
        }

        // Create Backup Goblins
        for (int i = 0; i < 6; i++)
        {
            BackupGoblins.AddBack(new Goblin());
        }


        // Set Random Goblin Direction
        var goblin = GoblinSquad.Head;
        Random rnd = new Random();
        var angle = rnd.NextDouble() * 2 * Math.PI;
        goblinDirection = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        CastleGameRenderer.CheckWallCollision(goblin.Item, ref goblinDirection);


        // Set Active Wizard and Next Spell Time
        ActiveWizard = WizardSquad.Head;
        nextSpellTime = (uint)(15 + rnd.Next(-5, 6));
        recoveryFrameCount = 0;
    }

    protected override void Update(uint currentFrame)
    {
        UpdateSpells(currentFrame);
        UpdateGoblins(currentFrame);
        UpdateWizards(currentFrame);
        CheckGoblinDefeat();
    }

    private void UpdateSpells(uint currentFrame)
    {
        var spellNode = Spells.Head;
        while (spellNode != null)
        {
            var spell = spellNode.Item;
            spell.MoveTowards(new Vector2(0, -10), Spell.Speed); // Move up the screen

            var nextSpellNode = spellNode.Next;
            if (CastleGameRenderer.IsOffScreen(spell))
            {
                Spells.Remove(spellNode);
            }
            else
            {
                HandleSpellGoblinCollisions(spell, spellNode);
            }
            spellNode = nextSpellNode;
        }
    }

    private void HandleSpellGoblinCollisions(Spell spell, Node<Spell> spellNode)
    {
        var goblinNode = GoblinSquad.Head;
        while (goblinNode != null) 
        {
            var nextGoblinNode = goblinNode.Next;
            while (spellNode != null)
            {
                
                if (spell.Colliding(goblinNode.Item))
                {
                    Spells.Remove(spellNode);
                    GoblinSquad.Remove(goblinNode);


                    Random rnd = new Random();
                    var angle = rnd.NextDouble() * 2 * Math.PI;
                    var newGoblinDirection = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
                    if (GoblinSquad.Head != null)
                    {
                        GoblinSquad.Head.Item.Move(newGoblinDirection); // New direction after collision
                    }
                   
                }
                spellNode = spellNode.Next;
                
            }
            goblinNode = nextGoblinNode;
        }
        
    }

    private void UpdateGoblins(uint currentFrame)
    {
        CheckGoblinReinforcements();
        var currGoblin = GoblinSquad.Head;
        if (currGoblin != null)
        {
            var leaderGoblin = currGoblin.Item;
            leaderGoblin.Move(goblinDirection);
            CastleGameRenderer.CheckWallCollision(leaderGoblin, ref goblinDirection);

            var nextGoblin = currGoblin.Next;
            while (nextGoblin != null)
            {
                nextGoblin.Item.MoveTowards(leaderGoblin, 1f);
                CastleGameRenderer.CheckWallCollision(nextGoblin.Item, ref goblinDirection);
                nextGoblin = nextGoblin?.Next;
            }
        }
    }

    private void UpdateWizards(uint currentFrame)
    {
        if (currentFrame >= nextSpellTime && ActiveWizard != null)
        {
            CastSpell(currentFrame);
        }

        UpdateRecoveryQueue(currentFrame);
    }

    private void CastSpell(uint currentFrame)
    {
        var activeWizard = ActiveWizard.Item;
        if (activeWizard.Energy > 0)
        {
            Spell newSpell = new Spell(activeWizard.SpellType, activeWizard.Position);
            Spells.AddBack(newSpell);
            activeWizard.Energy -= activeWizard.SpellLevel;
            ActiveWizard = ActiveWizard.Next ?? WizardSquad.Head;
            Random rnd = new Random();
            nextSpellTime = (uint)(currentFrame + 15 + rnd.Next(-5, 6));
        }
    }

    private void UpdateRecoveryQueue(uint currentFrame)
    {
        while (ActiveWizard != null && ActiveWizard.Item.Energy <= 0)
        {
            //remove from wizardsquad
            WizardSquad.Remove(ActiveWizard);
            //Add to recovery queue
            RecoveryQueue.Enqueue(ActiveWizard.Item);
            //set new activeWizard
            ActiveWizard = ActiveWizard.Next ?? WizardSquad.Head;
        }

        //Determine if any Wizard in queue
        if (!RecoveryQueue.IsEmpty)
        {
            Wizard currentWizard = RecoveryQueue.Peek();

            //Replenish energy every 5 frames
            if (currentFrame % 5 == 0)
            {
                currentWizard.Energy += 1;
            }

            //determine if wizard has recovered

            if (currentWizard.Energy >= currentWizard.MaxEnergy)
            {
                Wizard recoveredWizard = RecoveryQueue.Dequeue();
                if (ActiveWizard != null)
                {
                    WizardSquad.InsertBefore(ActiveWizard, recoveredWizard);
                }
                else
                {
                    WizardSquad.AddBack(recoveredWizard);
                }

            }

        }
    }

    private void CheckGoblinReinforcements()
    {
        if (GoblinSquad.Count <= 3 && BackupGoblins.Count > 0)
        {
            GoblinSquad.AppendAll(BackupGoblins);
        }

    }

    private void CheckGoblinDefeat()
    {
        if (GoblinSquad.Count == 0)
        {
            Pause();
            System.Console.WriteLine("Goblins Defeated!");
        }
    }
}