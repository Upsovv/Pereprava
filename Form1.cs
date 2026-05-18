using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Pereprava
{
    public partial class Form1 : Form
    {
        private GameEngine game;
        private Person selectedPerson;

        public Form1()
        {
            InitializeComponent();
            game = new GameEngine();
            RefreshUI();
        }

        private void RefreshUI()
        {
            listBoxLeft.Items.Clear();
            listBoxRight.Items.Clear();
            listBoxBoat.Items.Clear();

            foreach (var p in game.GetPeopleOnCoast(Coast.Left))
                listBoxLeft.Items.Add(p);
            foreach (var p in game.GetPeopleOnCoast(Coast.Right))
                listBoxRight.Items.Add(p);
            foreach (var p in game.GetBoatPassengers())
                listBoxBoat.Items.Add(p);

            UpdateBoatPosition();
            UpdateMoveButton();
            UpdateCrossButton();
        }

        private void UpdateBoatPosition()
        {
            if (game.GetBoatLocation() == Coast.Left)
            {
                listBoxBoat.Location = new Point(231, 135);
                lblBoat.Location = new Point(251, 119);
            }
            else
            {
                listBoxBoat.Location = new Point(450, 135);
                lblBoat.Location = new Point(474, 119);
            }
        }

        private void UpdateMoveButton()
        {
            if (selectedPerson == null)
            {
                btnMove.Enabled = false;
                return;
            }

            bool isInBoat = game.GetBoatPassengers().Contains(selectedPerson);
            btnMove.Text = isInBoat ? "← Из лодки" : "→ В лодку";
            btnMove.Enabled = isInBoat || selectedPerson.Location == game.GetBoatLocation();
        }

        private void UpdateCrossButton() => btnCross.Enabled = game.GetBoatPassengers().Count > 0;

        private void ClearSelection()
        {
            selectedPerson = null;
            listBoxLeft.ClearSelected();
            listBoxRight.ClearSelected();
            listBoxBoat.ClearSelected();
        }

        private void listBoxLeft_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxLeft.SelectedItem != null)
            {
                selectedPerson = (Person)listBoxLeft.SelectedItem;
                listBoxRight.ClearSelected();
                listBoxBoat.ClearSelected();
                UpdateMoveButton();
            }
        }

        private void listBoxRight_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRight.SelectedItem != null)
            {
                selectedPerson = (Person)listBoxRight.SelectedItem;
                listBoxLeft.ClearSelected();
                listBoxBoat.ClearSelected();
                UpdateMoveButton();
            }
        }

        private void listBoxBoat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxBoat.SelectedItem != null)
            {
                selectedPerson = (Person)listBoxBoat.SelectedItem;
                listBoxLeft.ClearSelected();
                listBoxRight.ClearSelected();
                UpdateMoveButton();
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            if (selectedPerson == null) return;

            (bool success, string error) result;
            if (game.GetBoatPassengers().Contains(selectedPerson))
                result = game.RemoveFromBoat(selectedPerson);
            else
                result = game.AddToBoat(selectedPerson);

            if (result.success)
            {
                RefreshUI();
                ClearSelection();
            }
            else
            {
                MessageBox.Show(result.error, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCross_Click(object sender, EventArgs e)
        {
            var result = game.CrossBoat();
            if (result.success)
            {
                RefreshUI();
                ClearSelection();
                if (game.IsGameWon())
                {
                    btnMove.Enabled = false;
                    btnCross.Enabled = false;
                    MessageBox.Show("ПОБЕДА! Все переправились!", "Игра завершена",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show(result.error, "Ошибка переправы", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            game.ResetGame();
            RefreshUI();
            ClearSelection();
        }
    }
}