using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YOKOE_IT201WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Action<Control.ControlCollection> func = null;
            func = (controls) =>
            {
                foreach (Control control in controls)
                {
                    if (control is TextBox)
                    {
                        (control as TextBox).Clear();
                    }
                    else
                    {
                        func(control.Controls);
                    }
                }
            };
            func(Controls);
        }

        private double CalculatePercentage(string scoreText, string totalText)
        {
            try
            {
                double score = double.Parse(scoreText);
                double total = double.Parse(totalText);

                if (score > total)
                {
                    MessageBox.Show("Score cannot be greater than Total.");
                    return -1;
                }
                else if (score < 0 || total < 0)
                {
                    MessageBox.Show("Values must not be negative.");
                    return -1;
                }
                return (score / total) * 60 + 40;
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers.");
                return -1;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Total score cannot be zero.");
                return -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}");
                return -1;
            }
        }

        private double GetGroupAverage(TextBox[] scoreBoxes, TextBox[] totalBoxes, TextBox[] percentageBoxes)
        {
            double sum = 0;
            int validItemsCount = 0;

            for (int i = 0; i < scoreBoxes.Length; i++)
            {
                string sText = scoreBoxes[i].Text;
                string tText = totalBoxes[i].Text;
                if (string.IsNullOrWhiteSpace(sText) && string.IsNullOrWhiteSpace(tText))
                {
                    percentageBoxes[i].Text = "";
                    continue;
                }
                else if (string.IsNullOrWhiteSpace(sText))
                {
                    sText = "0";
                    scoreBoxes[i].Text = "0";
                }
                else if (string.IsNullOrWhiteSpace(tText))
                {
                    MessageBox.Show("You entered a score but forgot the Total.");
                    return -1;
                }
                double percentage = CalculatePercentage(sText, tText);
                if (percentage == -1) return -1;
                percentageBoxes[i].Text = percentage.ToString("0.00");
                sum += percentage;
                validItemsCount++;
            }
            if (validItemsCount == 0) return 0;
            return sum / validItemsCount;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            TextBox[] p_cpScores = { pA1, 
                                     pA2,
                                     pSW1,
                                     pSW2,
                                     pRec1,
                                     pRec2 };

            TextBox[] p_cpTotals = { pTA1,
                                     pTA2,
                                     pTSW1,
                                     pTSW2,
                                     pTRec1,
                                     pTRec2 };

            TextBox[] p_cpPercents = { pPA1,
                                       pPA2,
                                       pPSW1,
                                       pPSW2,
                                       pPRec1,
                                       pPRec2 };

            double prelimCP = GetGroupAverage(p_cpScores, p_cpTotals, p_cpPercents);
            if (prelimCP == -1) return;

            TextBox[] p_labScores = { pLab1, 
                                      pLab2,
                                      pLab3,
                                      pLab4 };

            TextBox[] p_labTotals = { pTLab1,
                                      pTLab2,
                                      pTLab3,
                                      pTLab4 };

            TextBox[] p_labPercents = { pPLab1, 
                                        pPLab2, 
                                        pPLab3, 
                                        pPLab4 };

            double prelimLab = GetGroupAverage(p_labScores, p_labTotals, p_labPercents);
            if (prelimLab == -1) return;

            TextBox[] p_quizScores = { pQ1, 
                                       pQ2, 
                                       pQ3 };

            TextBox[] p_quizTotals = { pTQ1, 
                                       pTQ2, 
                                       pTQ3 };

            TextBox[] p_quizPercents = { pPQ1, 
                                         pPQ2, 
                                         pPQ3 };

            double prelimQuiz = GetGroupAverage(p_quizScores, p_quizTotals, p_quizPercents);
            if (prelimQuiz == -1) return;

            TextBox[] p_labExamScores = { pLE1, 
                                          pLE2 };

            TextBox[] p_labExamTotals = { pTLE1, 
                                          pTLE2 };

            TextBox[] p_labExamPercents = { pPLE1, 
                                            pPLE2 };

            double prelimLabExam = GetGroupAverage(p_labExamScores, p_labExamTotals, p_labExamPercents);
            if (prelimLabExam == -1) return;

            double prelimWritten = CalculatePercentage(pWE.Text, pTWE.Text);
            if (prelimWritten == -1) return;

            pPWE.Text = prelimWritten.ToString("0.00");

            pCPAvg.Text = (prelimCP).ToString("0.00");
            pLabAvg.Text = (prelimLab).ToString("0.00");
            pQAvg.Text = (prelimQuiz).ToString("0.00");
            pLEAvg.Text = (prelimLabExam).ToString("0.00");

            pWCP.Text = (prelimCP * 0.10).ToString("0.00");
            pWLab.Text = (prelimLab * 0.10).ToString("0.00");
            pWQ.Text = (prelimQuiz * 0.20).ToString("0.00");
            pWLE.Text = (prelimLabExam * 0.20).ToString("0.00");
            pWWE.Text = (prelimWritten * 0.40).ToString("0.00");

            double prelimGrade = (prelimCP * 0.10) + (prelimLab * 0.10) + (prelimQuiz * 0.20) + (prelimLabExam * 0.20) + (prelimWritten * 0.40);
            pAvgComp.Text = prelimGrade.ToString("0.00");
            pAvg.Text = prelimGrade.ToString("0.00");


            TextBox[] m_cpScores = { mA1,
                         mA2,
                         mSW1,
                         mSW2,
                         mRec1,
                         mRec2 };

            TextBox[] m_cpTotals = { mTA1,
                         mTA2,
                         mTSW1,
                         mTSW2,
                         mTRec1,
                         mTRec2 };

            TextBox[] m_cpPercents = { mPA1,
                           mPA2,
                           mPSW1,
                           mPSW2,
                           mPRec1,
                           mPRec2 };

            double midtermCP = GetGroupAverage(m_cpScores, m_cpTotals, m_cpPercents);
            if (midtermCP == -1) return;

            TextBox[] m_labScores = { mLab1,
                          mLab2,
                          mLab3,
                          mLab4 };

            TextBox[] m_labTotals = { mTLab1,
                          mTLab2,
                          mTLab3,
                          mTLab4 };

            TextBox[] m_labPercents = { mPLab1,
                            mPLab2,
                            mPLab3,
                            mPLab4 };

            double midtermLab = GetGroupAverage(m_labScores, m_labTotals, m_labPercents);
            if (midtermLab == -1) return;

            TextBox[] m_quizScores = { mQ1,
                           mQ2,
                           mQ3 };

            TextBox[] m_quizTotals = { mTQ1,
                           mTQ2,
                           mTQ3 };

            TextBox[] m_quizPercents = { mPQ1,
                             mPQ2,
                             mPQ3 };

            double midtermQuiz = GetGroupAverage(m_quizScores, m_quizTotals, m_quizPercents);
            if (midtermQuiz == -1) return;

            TextBox[] m_labExamScores = { mLE1,
                              mLE2 };

            TextBox[] m_labExamTotals = { mTLE1,
                              mTLE2 };

            TextBox[] m_labExamPercents = { mPLE1,
                                mPLE2 };

            double midtermLabExam = GetGroupAverage(m_labExamScores, m_labExamTotals, m_labExamPercents);
            if (midtermLabExam == -1) return;

            double midtermWritten = CalculatePercentage(mWE.Text, mTWE.Text);
            if (midtermWritten == -1) return;

            mPWE.Text = midtermWritten.ToString("0.00");

            mCPAvg.Text = (midtermCP).ToString("0.00");
            mLabAvg.Text = (midtermLab).ToString("0.00");
            mQAvg.Text = (midtermQuiz).ToString("0.00");
            mLEAvg.Text = (midtermLabExam).ToString("0.00");

            mWCP.Text = (midtermCP * 0.10).ToString("0.00");
            mWLab.Text = (midtermLab * 0.10).ToString("0.00");
            mWQ.Text = (midtermQuiz * 0.20).ToString("0.00");
            mWLE.Text = (midtermLabExam * 0.20).ToString("0.00");
            mWWE.Text = (midtermWritten * 0.40).ToString("0.00");

            double midtermGrade = (midtermCP * 0.10) + (midtermLab * 0.10) + (midtermQuiz * 0.20) + (midtermLabExam * 0.20) + (midtermWritten * 0.40);
            mAvgComp.Text = midtermGrade.ToString("0.00");
            mAvg.Text = midtermGrade.ToString("0.00");


            TextBox[] f_cpScores = { fA1,
                         fA2,
                         fSW1,
                         fSW2,
                         fRec1,
                         fRec2 };

            TextBox[] f_cpTotals = { fTA1,
                         fTA2,
                         fTSW1,
                         fTSW2,
                         fTRec1,
                         fTRec2 };

            TextBox[] f_cpPercents = { fPA1,
                           fPA2,
                           fPSW1,
                           fPSW2,
                           fPRec1,
                           fPRec2 };

            double finalsCP = GetGroupAverage(f_cpScores, f_cpTotals, f_cpPercents);
            if (finalsCP == -1) return;

            TextBox[] f_labScores = { fLab1,
                          fLab2,
                          fLab3,
                          fLab4 };

            TextBox[] f_labTotals = { fTLab1,
                          fTLab2,
                          fTLab3,
                          fTLab4 };

            TextBox[] f_labPercents = { fPLab1,
                            fPLab2,
                            fPLab3,
                            fPLab4 };

            double finalsLab = GetGroupAverage(f_labScores, f_labTotals, f_labPercents);
            if (finalsLab == -1) return;

            TextBox[] f_quizScores = { fQ1,
                           fQ2,
                           fQ3 };

            TextBox[] f_quizTotals = { fTQ1,
                           fTQ2,
                           fTQ3 };

            TextBox[] f_quizPercents = { fPQ1,
                             fPQ2,
                             fPQ3 };

            double finalsQuiz = GetGroupAverage(f_quizScores, f_quizTotals, f_quizPercents);
            if (finalsQuiz == -1) return;

            TextBox[] f_finalProjectScores = { fPres,
                              fMan };

            TextBox[] f_finalProjectTotals = { fTPres,
                              fTMan };

            TextBox[] f_finalProjectPercents = { fPPres,
                                fPMan };

            double finalsFP= GetGroupAverage(f_finalProjectScores, f_finalProjectTotals, f_finalProjectPercents);
            if (finalsFP == -1) return;

            double finalsWritten = CalculatePercentage(fWE.Text, fTWE.Text);
            if (finalsWritten == -1) return;

            fPWE.Text = finalsWritten.ToString("0.00");

            fCPAvg.Text = (finalsCP).ToString("0.00");
            fLabAvg.Text = (finalsLab).ToString("0.00");
            fQAvg.Text = (finalsQuiz).ToString("0.00");
            fFPAvg.Text = (finalsFP).ToString("0.00");

            fWCP.Text = (finalsCP * 0.10).ToString("0.00");
            fWLab.Text = (finalsLab * 0.10).ToString("0.00");
            fWQ.Text = (finalsQuiz * 0.20).ToString("0.00");
            fWFP.Text = (finalsFP * 0.20).ToString("0.00");
            fWWE.Text = (finalsWritten * 0.40).ToString("0.00");

            double finalsGrade = (finalsCP * 0.05) + (finalsLab * 0.10) + (finalsQuiz * 0.20) + (finalsFP * 0.25) + (finalsWritten * 0.40);
            fAvgComp.Text = finalsGrade.ToString("0.00");
            fAvg.Text = finalsGrade.ToString("0.00");

            double finalComputedGrade = (prelimGrade/3) + (midtermGrade/3) + (finalsGrade/3);
            wholeSemAvg.Text = finalComputedGrade.ToString("0.00");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void tlpWholeWindow_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
