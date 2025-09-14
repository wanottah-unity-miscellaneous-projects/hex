
using UnityEngine;

//
// Hex v2025.09.14
//
// v2025.09.14
//

public class GameController : MonoBehaviour
{

    private int i;

    private int j;

    private int k;

    private bool IsOver = true;

    private bool IsStart0;

    private int Start;

    private int Start0;

    private int MaxSize = 13;

    private int Size = 11;


    private bool IsRunning = false;

    private bool IsBlinking = false;

    private string LastEvent = "";


    private int MoveCount;

    private int MaxMoveCount;

    private int MaxFld; // = Size * Size;

    private bool IsSwap;

    private int ActiveColor = 0;


    //    var IsPlayer = new Array(2);

    //    var Level = new Array(2);

    //    var ImgNum = new Array(MaxSize);




    private void InitStart()
    {
        MaxFld = Size * Size;

        //for (i=0; i<MaxSize; i++)
        //  ImgNum[i] = new Array(MaxSize);
        //    var Fld = new Array(MaxSize);

        //for (i=0; i<MaxSize; i++)
        //  Fld[i] = new Array(MaxSize);
        //    var Pot = new Array(MaxSize);

        //for (i=0; i<MaxSize; i++)
        //  Pot[i] = new Array(MaxSize); 

        //for (i=0; i<MaxSize; i++)
        //{ for (j=0; j<MaxSize; j++)
        //    Pot[i][j] = new Array(4);
        //}

        //var Bridge = new Array(MaxSize);

        //for (i = 0; i < MaxSize; i++)
        //    Bridge[i] = new Array(MaxSize);

        //for (i = 0; i < MaxSize; i++)
        //{
        //    for (j = 0; j < MaxSize; j++)
        //        Bridge[i][j] = new Array(4);
        //}

        //var Upd = new Array(MaxSize);

        //for (i = 0; i < MaxSize; i++)
        //    Upd[i] = new Array(MaxSize);

        //var History = new Array(MaxFld + 1);

        //for (i = 0; i < MaxFld + 1; i++)
        //    History[i] = new Array(2);

        //var Pic = new Array(3);

        //Pic[0] = new Image();

        //Pic[0].src = "hex_r.gif";

        //Pic[1] = new Image();

        //Pic[1].src = "hex_t.gif";

        //Pic[2] = new Image();

        //Pic[2].src = "hex_b.gif";

        //var BGPic11 = new Image();

        //BGPic11.src = "hex_bg11.gif";

        //var BGPic9 = new Image();

        //BGPic9.src = "hex_bg9.gif";

        //var BGPic13 = new Image();

        //BGPic13.src = "hex_bg13.gif";


        //IsStart0 = true;

        //IsPlayer[0] = true;

        //IsPlayer[1] = false;

        //Level[0] = 2;

        //Level[1] = 3;
    }



    private void SetSize(int nn)
    {
        //    var ii;
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "SetSize(" + nn + ");"; return; }
        //    Size = nn;
        //    MaxFld = Size * Size;
        //    History = new Array(MaxFld + 1);
        //    for (ii = 0; ii < MaxFld + 1; ii++)
        //        History[ii] = new Array(2);
        //    document.getElementById('Board').innerHTML = GetBoardTable();
        //    document.getElementById('AI').innerHTML = GetAITable();
        //    Init();
    }


    private void Init()
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "Init();"; return; }

        //    var ii, jj;

        //    for (ii = 0; ii < Size; ii++)
        //    {
        //        for (jj = 0; jj < Size; jj++)
        //            Fld[ii][jj] = 0;
        //    }

        //    if (IsStart0) Start0 = true;
        //    else Start0 = false;

            MoveCount = 0;

            MaxMoveCount = 0;

            RefreshScreen();

            WritePot(true);

            IsOver = false;

        //    if ((MoveCount + Start0) % 2 == 0) window.document.OptionsForm.Msg.value = " Blue to move.";
        //    else window.document.OptionsForm.Msg.value = " Red to move.";
    }


    private void SetOption(int nn, int mm)
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "SetOption(" + nn + "," + mm + ");"; return; }
        //    if (nn < 2)
        //    {
        //        if (mm == 0)
        //            IsPlayer[nn] = true;
        //        else
        //            IsPlayer[nn] = false;
        //    }
        //    else IsStart0 = mm;
    }


    private void SetLevel(int nn, int mm)
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "SetLevel(" + nn + "," + mm + ");"; return; }
        //    Level[nn] = mm;
    }


    //var IsAI = 0;

    private void ShowAI(int bb)
    {
        //    var ww;
        //    IsAI = bb;
        //    if (IsAI)
        //    {
        //        WritePot(true);
        //        document.getElementById('AI').style.display = '';
        //        ww = parseInt(window.top.innerWidth);
        //        if (ww < 840) window.top.resizeBy(840 - ww, 0);
        //    }
        //    else document.getElementById('AI').style.display = 'none';
    }


    private void Timer()
    {
        //    if ((LastEvent != "") && (!IsBlinking))
        //    {
        //        eval(LastEvent);
        //        LastEvent = "";
        //        return;
        //    }
        //    if (IsOver) return;
        //    if ((IsRunning) || (IsBlinking)) return;
        //    if (IsPlayer[(MoveCount + Start0 + 1) % 2]) { WritePot(true); return; }
        //    IsRunning = true;
        //    var ll = Level[(MoveCount + Start0 + 1) % 2];
        //    if (SwapTest()) return;
        //    GetPot(ll);
        //    setTimeout("GetBestMove(" + (((MoveCount + 1 + Start0) % 2) * 2 - 1) + "," + ll + ")", 10);
    }


    private void Back()
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "Back();"; return; }
        //    if (MoveCount > 0)
        //    {
        //        IsOver = false;
        //        MoveCount--;
        //        var ii = History[MoveCount][0];
        //        var jj = History[MoveCount][1];
        //        if ((MoveCount == 1) && (IsSwap))
        //        {
        //            Fld[jj][ii] = 0;
        //            RefreshPic(jj, ii);
        //            Fld[ii][jj] = ((MoveCount + Start0) % 2) * 2 - 1;
        //            RefreshPic(ii, jj);
        //        }
        //        else
        //        {
        //            Fld[ii][jj] = 0;
        //            RefreshPic(ii, jj);
        //        }
        //        if (MoveCount < 10)
        //            window.document.OptionsForm.Moves.value = " " + MoveCount + " ";
        //        else
        //            window.document.OptionsForm.Moves.value = MoveCount;
        //        if ((MoveCount + Start0) % 2 == 0) window.document.OptionsForm.Msg.value = " Blue to move.";
        //        else window.document.OptionsForm.Msg.value = " Red to move.";
        //        WritePot(true);
        //    }
    }


    private void Replay()
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "Replay();"; return; }
        //    if (MoveCount < MaxMoveCount)
        //    {
        //        var ii = History[MoveCount][0];
        //        var jj = History[MoveCount][1];
        //        if (MoveCount < MaxMoveCount - 1) { MakeMove(ii, jj, false); WritePot(true); }
        //        else MakeMove(ii, jj, true);
        //    }
    }


    private void GetMoveList()
    {
        //    var ii, jj, nn, ss = "";
        //    for (nn = 0; nn < MaxMoveCount; nn++)
        //    {
        //        ii = History[nn][0];
        //        jj = History[nn][1];
        //        if (nn > 0) ss += " ";
        //        ss += String.fromCharCode(65 + jj) + (ii + 1);
        //    }
        //    window.document.OptionsForm.MoveList.value = ss;
    }


    private void ApplyMoveList()
    {
        //    if ((IsRunning) || (IsBlinking)) { LastEvent += "ApplyMoveList();"; return; }
        //    Init();
        //    var ii, jj, nn, ss = window.document.OptionsForm.MoveList.value;
        //    ss = ss.split(" ");
        //    for (nn = 0; nn < ss.length; nn++)
        //    {
        //        jj = ss[nn].charCodeAt(0) - 65;
        //        ii = parseInt(ss[nn].substr(1, 2)) - 1;
        //        if (isNaN(ii) || isNaN(jj) || (ii < 0) || (jj < 0) || (ii >= Size) || (jj >= Size)) return;
        //        if (nn < ss.length - 1) MakeMove(ii, jj, false);
        //        else MakeMove(ii, jj, true);
        //    }
    }


    private void SwapTest()
    {
        //    if (!window.document.OptionsForm.Swap.checked) return (false);
        //        var ii, jj;
        //        if (MoveCount == 0)
        //        {
        //            ii = random(4);
        //            jj = random(4 - ii);
        //            if (random(2) < 1)
        //            {
        //                ii = Size - 1 - ii;
        //                jj = Size - 1 - jj;
        //            }
        //            MakeMove(ii, jj, false);
        //            WritePot(true);
        //            IsRunning = false;
        //            return (true);
        //        }
        //        if (MoveCount == 1)
        //        {
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                {
        //                    if (Fld[ii][jj] != 0)
        //                    {
        //                        if ((ii + jj < 2) || (ii + jj > 2 * Size - 4)) return (false);
        //                        if ((ii + jj == 2) || (ii + jj == 2 * Size - 4)) { if (random(2) < 1) return (false); }
        //                        MakeMove(ii, jj, false);
        //                        WritePot(true);
        //                        IsRunning = false;
        //                        return (true);
        //                    }
        //                }
        //            }
        //        }
        //        return (false);
    }


    private void MakeMove(int ii, int jj, int oo)
    {
        //        var ccol, kk, iis = ii, jjs = jj;
        //        if (MoveCount == 1)
        //        {
        //            if (Fld[ii][jj] != 0)
        //            {
        //                Fld[ii][jj] = 0;
        //                RefreshPic(ii, jj);
        //                iis = jj;
        //                jjs = ii;
        //                IsSwap = 1;
        //            }
        //            else IsSwap = 0;
        //        }
        //        ccol = ((MoveCount + 1 + Start0) % 2) * 2 - 1;
        //        Fld[iis][jjs] = ccol;
        //        RefreshPic(iis, jjs);
        //        if (History[MoveCount][0] != ii)
        //        {
        //            History[MoveCount][0] = ii;
        //            MaxMoveCount = MoveCount + 1;
        //        }
        //        if (History[MoveCount][1] != jj)
        //        {
        //            History[MoveCount][1] = jj;
        //            MaxMoveCount = MoveCount + 1;
        //        }
        //        MoveCount++;
        //        if (MaxMoveCount < MoveCount)
        //            MaxMoveCount = MoveCount;
        //        if (MoveCount < 10)
        //            window.document.OptionsForm.Moves.value = " " + MoveCount + " ";
        //        else
        //            window.document.OptionsForm.Moves.value = MoveCount;
        //        if ((MoveCount + Start0) % 2 == 0) window.document.OptionsForm.Msg.value = " Blue to move.";
        //        else window.document.OptionsForm.Msg.value = " Red to move.";
        //        if ((MoveCount == 2) && (IsSwap > 0))
        //            window.document.OptionsForm.Msg.value = " Swap." + window.document.OptionsForm.Msg.value;
        //        if (!oo) return;
        //        GetPot(0);
        //        //GetPot(2); ShowPot();

        WritePot(true);

        //        if (ccol < 0)
        //        {
        //            if ((Pot[ii][jj][2] > 0) || (Pot[ii][jj][3] > 0)) return;
        //            window.document.OptionsForm.Msg.value = " Red has won !";
        //            Blink(0);
        //        }
        //        else
        //        {
        //            if ((Pot[ii][jj][0] > 0) || (Pot[ii][jj][1] > 0)) return;
        //            window.document.OptionsForm.Msg.value = " Blue has won !";
        //            Blink(0);
        //        }

        //        IsOver = true;
    }


    private void random(int nn)
    {
        //        return (Math.floor(Math.random() * 1000) % nn);
    }


    private void ShowPot()
    {
        //        var ii, jj;
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //                window.document.images[ImgNum[ii][jj]].title =
        //                  Math.round(Pot[ii][jj][2]) + "\n" +
        //                  Math.round(Pot[ii][jj][0]) + "|" +
        //                  Math.round(Pot[ii][jj][1]) + "->" +
        //                  Math.round(Pot[ii][jj][0] + Pot[ii][jj][1]) + "\n" +
        //                  Math.round(Pot[ii][jj][3]) + "->" +
        //                  Math.round(Pot[ii][jj][2] + Pot[ii][jj][3]) + "\n" +
        //                  Math.round(Pot[ii][jj][0] + Pot[ii][jj][1] + Pot[ii][jj][2] + Pot[ii][jj][3]) + "\n" +
        //                  Math.round(Bridge[ii][jj][2]) + "\n" +
        //                  Math.round(Bridge[ii][jj][0]) + "|" +
        //                  Math.round(Bridge[ii][jj][1]) + "->" +
        //                  Math.round(Bridge[ii][jj][0] + Bridge[ii][jj][1]) + "\n" +
        //                  Math.round(Bridge[ii][jj][3]) + "->" +
        //                  Math.round(Bridge[ii][jj][2] + Bridge[ii][jj][3]) + "\n" +
        //                  Math.round(Bridge[ii][jj][0] + Bridge[ii][jj][1] + Bridge[ii][jj][2] + Bridge[ii][jj][3]) + "\n" +
        //                  Math.round(Pot[ii][jj][0] + Pot[ii][jj][1] + Pot[ii][jj][2] + Pot[ii][jj][3] -
        //                  Bridge[ii][jj][0] - Bridge[ii][jj][1] - Bridge[ii][jj][2] - Bridge[ii][jj][3]);
        //        }
    }


    private void RedPotCol(int vv)
    {
        //        var xx = 0, hh = "0123456789abcdef";
        //        if (vv > 0) xx = vv;
        //        var nn = Math.floor(255 / (1 + xx / 255));
        //        return ("#" + hh.charAt(Math.floor(nn / 16)) + hh.charAt(nn % 16) + "0000");
    }


    private void BluePotCol(int vv)
    {
        //        var xx = 0, hh = "0123456789abcdef";
        //        if (vv > 0) xx = vv;
        //        var nn = Math.floor(255 / (1 + xx / 255));
        //        return ("#0000" + hh.charAt(Math.floor(nn / 16)) + hh.charAt(nn % 16));
    }


    private void WritePot(bool bb)
    {
        //        var ii, jj;
        //        if (!IsAI) return;
        //        if (bb) GetPot(2);
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //            {
        //                window.document.getElementById("Pot0" + ii + "_" + jj).title = Math.round(Pot[ii][jj][0]);
        //                window.document.getElementById("Pot1" + ii + "_" + jj).title = Math.round(Pot[ii][jj][1]);
        //                window.document.getElementById("Pot2" + ii + "_" + jj).title = Math.round(Pot[ii][jj][2]);
        //                window.document.getElementById("Pot3" + ii + "_" + jj).title = Math.round(Pot[ii][jj][3]);
        //                window.document.getElementById("Pot0" + ii + "_" + jj).style.backgroundColor = BluePotCol(Pot[ii][jj][0]);
        //                window.document.getElementById("Pot1" + ii + "_" + jj).style.backgroundColor = BluePotCol(Pot[ii][jj][1]);
        //                window.document.getElementById("Pot2" + ii + "_" + jj).style.backgroundColor = RedPotCol(Pot[ii][jj][2]);
        //                window.document.getElementById("Pot3" + ii + "_" + jj).style.backgroundColor = RedPotCol(Pot[ii][jj][3]);
        //            }
        //        }
    }


    private void sign(int xx)
    {
        //        if (xx < 0) return (-1);
        //        if (xx > 0) return (1);
        //        return (0);
    }


    private void GetBestMove(int theCol, int theLevel)
    {
        //        var ii, jj, kk, ii_b, jj_b, ff = 0, ii_q = 0, jj_q = 0, cc, pp0, pp1;
        //        vv = new Array();
        //        if (MoveCount > 0) ff = 190 / (MoveCount * MoveCount);
        //        mm = 20000;
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //            {
        //                if (Fld[ii][jj] != 0)
        //                {
        //                    ii_q += 2 * ii + 1 - Size;
        //                    jj_q += 2 * jj + 1 - Size;
        //                }
        //            }
        //        }
        //        ii_q = sign(ii_q);
        //        jj_q = sign(jj_q);
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //            {
        //                if (Fld[ii][jj] == 0)
        //                {
        //                    mmp = Math.random() * (49 - theLevel * 16);
        //                    mmp += (Math.abs(ii - 5) + Math.abs(jj - 5)) * ff;
        //                    mmp += 8 * (ii_q * (ii - 5) + jj_q * (jj - 5)) / (MoveCount + 1);
        //                    if (theLevel > 2)
        //                    {
        //                        for (kk = 0; kk < 4; kk++)
        //                            mmp -= Bridge[ii][jj][kk];
        //                    }
        //                    pp0 = Pot[ii][jj][0] + Pot[ii][jj][1];
        //                    pp1 = Pot[ii][jj][2] + Pot[ii][jj][3];
        //                    mmp += pp0 + pp1;
        //                    if ((pp0 <= 268) || (pp1 <= 268)) mmp -= 400; //140+128
        //                    vv[ii * Size + jj] = mmp;
        //                    if (mmp < mm)
        //                    {
        //                        mm = mmp;
        //                        ii_b = ii;
        //                        jj_b = jj;
        //                    }
        //                }
        //            }
        //        }
        //        if (theLevel > 2)
        //        {
        //            mm += 108;
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                {
        //                    if (vv[ii * Size + jj] < mm)
        //                    {
        //                        if (theCol < 0)//red
        //                        {
        //                            if ((ii > 3) && (ii < Size - 1) && (jj > 0) && (jj < 3))
        //                            {
        //                                if (Fld[ii - 1][jj + 2] == -theCol)
        //                                {
        //                                    cc = CanConnectFarBorder(ii - 1, jj + 2, -theCol);
        //                                    if (cc < 2)
        //                                    {
        //                                        ii_b = ii;
        //                                        if (cc < -1) { ii_b--; cc++; }
        //                                        jj_b = jj - cc;
        //                                        mm = vv[ii * Size + jj];
        //                                    }
        //                                }
        //                            }
        //                            if ((ii > 0) && (ii < Size - 1) && (jj == 0))
        //                            {
        //                                if ((Fld[ii - 1][jj + 2] == -theCol) &&
        //                                  (Fld[ii - 1][jj] == 0) && (Fld[ii - 1][jj + 1] == 0) && (Fld[ii][jj + 1] == 0) && (Fld[ii + 1][jj] == 0))
        //                                { ii_b = ii; jj_b = jj; mm = vv[ii * Size + jj]; }
        //                            }
        //                            if ((ii > 0) && (ii < Size - 4) && (jj < Size - 1) && (jj > Size - 4))
        //                            {
        //                                if (Fld[ii + 1][jj - 2] == -theCol)
        //                                {
        //                                    cc = CanConnectFarBorder(ii + 1, jj - 2, -theCol);
        //                                    if (cc < 2)
        //                                    {
        //                                        ii_b = ii;
        //                                        if (cc < -1) { ii_b++; cc++; }
        //                                        jj_b = jj + cc;
        //                                        mm = vv[ii * Size + jj];
        //                                    }
        //                                }
        //                            }
        //                            if ((ii > 0) && (ii < Size - 1) && (jj == Size - 1))
        //                            {
        //                                if ((Fld[ii + 1][jj - 2] == -theCol) &&
        //                                  (Fld[ii + 1][jj] == 0) && (Fld[ii + 1][jj - 1] == 0) && (Fld[ii][jj - 1] == 0) && (Fld[ii - 1][jj] == 0))
        //                                { ii_b = ii; jj_b = jj; mm = vv[ii * Size + jj]; }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            if ((jj > 3) && (jj < Size - 1) && (ii > 0) && (ii < 3))
        //                            {
        //                                if (Fld[ii + 2][jj - 1] == -theCol)
        //                                {
        //                                    cc = CanConnectFarBorder(ii + 2, jj - 1, -theCol);
        //                                    if (cc < 2)
        //                                    {
        //                                        jj_b = jj;
        //                                        if (cc < -1) { jj_b--; cc++; }
        //                                        ii_b = ii - cc;
        //                                        mm = vv[ii * Size + jj];
        //                                    }
        //                                }
        //                            }
        //                            if ((jj > 0) && (jj < Size - 1) && (ii == 0))
        //                            {
        //                                if ((Fld[ii + 2][jj - 1] == -theCol) &&
        //                                  (Fld[ii][jj - 1] == 0) && (Fld[ii + 1][jj - 1] == 0) && (Fld[ii + 1][jj] == 0) && (Fld[ii][jj + 1] == 0))
        //                                { ii_b = ii; jj_b = jj; mm = vv[ii * Size + jj]; }
        //                            }
        //                            if ((jj > 0) && (jj < Size - 4) && (ii < Size - 1) && (ii > Size - 4))
        //                            {
        //                                if (Fld[ii - 2][jj + 1] == -theCol)
        //                                {
        //                                    cc = CanConnectFarBorder(ii - 2, jj + 1, -theCol);
        //                                    if (cc < 2)
        //                                    {
        //                                        jj_b = jj;
        //                                        if (cc < -1) { jj_b++; cc++; }
        //                                        ii_b = ii + cc;
        //                                        mm = vv[ii * Size + jj];
        //                                    }
        //                                }
        //                            }
        //                            if ((jj > 0) && (jj < Size - 1) && (ii == Size - 1))
        //                            {
        //                                if ((Fld[ii - 2][jj + 1] == -theCol) &&
        //                                  (Fld[ii][jj + 1] == 0) && (Fld[ii - 1][jj + 1] == 0) && (Fld[ii - 1][jj] == 0) && (Fld[ii][jj - 1] == 0))
        //                                { ii_b = ii; jj_b = jj; mm = vv[ii * Size + jj]; }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        MakeMove(ii_b, jj_b, false);
        //        IsRunning = false;
        //        if (theCol < 0)
        //        {
        //            if ((Pot[ii_b][jj_b][2] > 140) || (Pot[ii_b][jj_b][3] > 140)) { WritePot(false); return; }
        //            window.document.OptionsForm.Msg.value = " Red has won !";
        //            Blink(-2);
        //        }
        //        else
        //        {
        //            if ((Pot[ii_b][jj_b][0] > 140) || (Pot[ii_b][jj_b][1] > 140)) { WritePot(false); return; }
        //            window.document.OptionsForm.Msg.value = " Blue has won !";
        //            Blink(-2);
        //        }
        //        IsOver = true;
    }


    private void CanConnectFarBorder(int nn, int mm, int cc)
    {
        //        var ii, jj;
        //        if (cc > 0) //blue
        //        {
        //            if (2 * mm < Size - 1)
        //            {
        //                for (ii = 0; ii < Size; ii++)
        //                {
        //                    for (jj = 0; jj < mm; jj++)
        //                    {
        //                        if ((jj - ii < mm - nn) && (ii + jj <= nn + mm) && (Fld[ii][jj] != 0)) return (2);
        //                    }
        //                }
        //                if (Fld[nn - 1][mm] == -cc) return (0);
        //                if (Fld[nn - 1][mm - 1] == -cc)
        //                {
        //                    if (GetFld(nn + 2, mm - 1) == -cc) return (0);
        //                    return (-1);
        //                }
        //                if (GetFld(nn + 2, mm - 1) == -cc) return (-2);
        //            }
        //            else
        //            {
        //                for (ii = 0; ii < Size; ii++)
        //                {
        //                    for (jj = Size - 1; jj > mm; jj--)
        //                    {
        //                        if ((jj - ii > mm - nn) && (ii + jj >= nn + mm) && (Fld[ii][jj] != 0)) return (2);
        //                    }
        //                }
        //                if (Fld[nn + 1][mm] == -cc) return (0);
        //                if (Fld[nn + 1][mm + 1] == -cc)
        //                {
        //                    if (GetFld(nn - 2, mm + 1) == -cc) return (0);
        //                    return (-1);
        //                }
        //                if (GetFld(nn - 2, mm + 1) == -cc) return (-2);
        //            }
        //        }
        //        else
        //        {
        //            if (2 * nn < Size - 1)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                {
        //                    for (ii = 0; ii < nn; ii++)
        //                    {
        //                        if ((ii - jj < nn - mm) && (ii + jj <= nn + mm) && (Fld[ii][jj] != 0)) return (2);
        //                    }
        //                }
        //                if (Fld[nn][mm - 1] == -cc) return (0);
        //                if (Fld[nn - 1][mm - 1] == -cc)
        //                {
        //                    if (GetFld(nn - 1, mm + 2) == -cc) return (0);
        //                    return (-1);
        //                }
        //                if (GetFld(nn - 1, mm + 2) == -cc) return (-2);
        //            }
        //            else
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                {
        //                    for (ii = Size - 1; ii > nn; ii--)
        //                    {
        //                        if ((ii - jj > nn - mm) && (ii + jj >= nn + mm) && (Fld[ii][jj] != 0)) return (2);
        //                    }
        //                }
        //                if (Fld[nn][mm + 1] == -cc) return (0);
        //                if (Fld[nn + 1][mm + 1] == -cc)
        //                {
        //                    if (GetFld(nn + 1, mm - 2) == -cc) return (0);
        //                    return (-1);
        //                }
        //                if (GetFld(nn + 1, mm - 2) == -cc) return (-2);
        //            }
        //        }
        //        return (1);
    }


    private void GetFld(int ii, int jj)
    {
        //        if (ii < 0) return (-1);
        //        if (jj < 0) return (1);
        //        if (ii >= Size) return (-1);
        //        if (jj >= Size) return (1);
        //        return (Fld[ii][jj]);
    }


    private void Blink(int nn)
    {
        //        IsRunning = true;
        //        IsBlinking = true;
        //        if (nn == -2)
        //        {
        //            setTimeout("Blink(-1)", 10);
        //            return;
        //        }
        //        if (nn == -1)
        //        {
        //            GetPot(0);
        //            WritePot(false);
        //            setTimeout("Blink(0)", 10);
        //            return;
        //        }
        //        if (nn == 14)
        //        {
        //            IsRunning = false;
        //            IsBlinking = false;
        //            if (LastEvent != "") eval(LastEvent);
        //            LastEvent = "";
        //            return;
        //        }
        //        var ii, jj, cc = (nn % 2) * (((MoveCount + Start0) % 2) * 2 - 1);
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //            {
        //                if ((Pot[ii][jj][0] + Pot[ii][jj][1] <= 0) || (Pot[ii][jj][2] + Pot[ii][jj][3] <= 0))
        //                {
        //                    Fld[ii][jj] = cc;
        //                    RefreshPic(ii, jj);
        //                }
        //            }
        //        }
        //        setTimeout("Blink(" + (nn + 1) + ")", 200);
    }


    private void GetPot(int llevel)
    {
        //        var ii, jj, kk, mm, mmp, nn, bb, dd = 128;
        //        ActiveColor = ((MoveCount + 1 + Start0) % 2) * 2 - 1;
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            for (jj = 0; jj < Size; jj++)
        //            {
        //                for (kk = 0; kk < 4; kk++)
        //                {
        //                    Pot[ii][jj][kk] = 20000;
        //                    Bridge[ii][jj][kk] = 0;
        //                }
        //            }
        //        }
        //        for (ii = 0; ii < Size; ii++)
        //        {
        //            if (Fld[ii][0] == 0) Pot[ii][0][0] = dd;//blue border
        //            else
        //            {
        //                if (Fld[ii][0] > 0) Pot[ii][0][0] = 0;
        //            }
        //            if (Fld[ii][Size - 1] == 0) Pot[ii][Size - 1][1] = dd;//blue border
        //            else
        //            {
        //                if (Fld[ii][Size - 1] > 0) Pot[ii][Size - 1][1] = 0;
        //            }
        //        }
        //        for (jj = 0; jj < Size; jj++)
        //        {
        //            if (Fld[0][jj] == 0) Pot[0][jj][2] = dd;//red border
        //            else
        //            {
        //                if (Fld[0][jj] < 0) Pot[0][jj][2] = 0;
        //            }
        //            if (Fld[Size - 1][jj] == 0) Pot[Size - 1][jj][3] = dd;//red border
        //            else
        //            {
        //                if (Fld[Size - 1][jj] < 0) Pot[Size - 1][jj][3] = 0;
        //            }
        //        }
        //        for (kk = 0; kk < 2; kk++)//blue potential
        //        {
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                    Upd[ii][jj] = true;
        //            }
        //            nn = 0;
        //            do
        //            {
        //                nn++;
        //                bb = 0;
        //                for (ii = 0; ii < Size; ii++)
        //                {
        //                    for (jj = 0; jj < Size; jj++)
        //                    {
        //                        if (Upd[ii][jj]) bb += SetPot(ii, jj, kk, 1, llevel);
        //                    }
        //                }
        //                for (ii = Size - 1; ii >= 0; ii--)
        //                {
        //                    for (jj = Size - 1; jj >= 0; jj--)
        //                    {
        //                        if (Upd[ii][jj]) bb += SetPot(ii, jj, kk, 1, llevel);
        //                    }
        //                }
        //            }
        //            while ((bb > 0) && (nn < 12));
        //        }
        //        for (kk = 2; kk < 4; kk++)//red potential
        //        {
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                    Upd[ii][jj] = true;
        //            }
        //            nn = 0;
        //            do
        //            {
        //                nn++;
        //                bb = 0;
        //                for (ii = 0; ii < Size; ii++)
        //                {
        //                    for (jj = 0; jj < Size; jj++)
        //                    {
        //                        if (Upd[ii][jj]) bb += SetPot(ii, jj, kk, -1, llevel);
        //                    }
        //                }
        //                for (ii = Size - 1; ii >= 0; ii--)
        //                {
        //                    for (jj = Size - 1; jj >= 0; jj--)
        //                    {
        //                        if (Upd[ii][jj]) bb += SetPot(ii, jj, kk, -1, llevel);
        //                    }
        //                }
        //            }
        //            while ((bb > 0) && (nn < 12));
        //        }
    }


    //    var vv = new Array(6);
    //    var tt = new Array(6);

    private void SetPot(int ii, int jj, int kk, int cc, int llevel)
    {
        //        Upd[ii][jj] = false;

        //        Bridge[ii][jj][kk] = 0;

        //        if (Fld[ii][jj] == -cc) return (0);

        //        var ll, mm, ddb = 0, nn, oo = 0, dd = 140, bb = 66;

        //        if (cc != ActiveColor) bb = 52;

        //        vv[0] = PotVal(ii + 1, jj, kk, cc);
        //        vv[1] = PotVal(ii, jj + 1, kk, cc);
        //        vv[2] = PotVal(ii - 1, jj + 1, kk, cc);
        //        vv[3] = PotVal(ii - 1, jj, kk, cc);
        //        vv[4] = PotVal(ii, jj - 1, kk, cc);
        //        vv[5] = PotVal(ii + 1, jj - 1, kk, cc);

        //        for (ll = 0; ll < 6; ll++)
        //        {
        //            if ((vv[ll] >= 30000) && (vv[(ll + 2) % 6] >= 30000))
        //            {
        //                if (vv[(ll + 1) % 6] < 0) ddb = +32;
        //                else vv[(ll + 1) % 6] += 128; //512;
        //            }
        //        }

        //        for (ll = 0; ll < 6; ll++)
        //        {
        //            if ((vv[ll] >= 30000) && (vv[(ll + 3) % 6] >= 30000))
        //            {
        //                ddb += 30;
        //            }
        //        }

        //        mm = 30000;

        //        for (ll = 0; ll < 6; ll++)
        //        {
        //            if (vv[ll] < 0)
        //            {
        //                vv[ll] += 30000;
        //                tt[ll] = 10;
        //            }
        //            else tt[ll] = 1;
        //            if (mm > vv[ll]) mm = vv[ll];
        //        }

        //        nn = 0;

        //        for (ll = 0; ll < 6; ll++)
        //        {
        //            if (vv[ll] == mm) nn += tt[ll];
        //        }

        //        if (llevel > 1)
        //        {
        //            Bridge[ii][jj][kk] = nn / 5;
        //            if ((nn >= 2) && (nn < 10)) { Bridge[ii][jj][kk] = bb + nn - 2; mm -= 32; }
        //            if (nn < 2)
        //            {
        //                oo = 30000;
        //                for (ll = 0; ll < 6; ll++)
        //                {
        //                    if ((vv[ll] > mm) && (oo > vv[ll])) oo = vv[ll];
        //                }
        //                if (oo <= mm + 104) { Bridge[ii][jj][kk] = bb - (oo - mm) / 4; mm -= 64; }
        //                mm += oo;
        //                mm /= 2;
        //            }
        //        }

        //        if ((ii > 0) && (ii < Size - 1) && (jj > 0) && (jj < Size - 1)) Bridge[ii][jj][kk] += ddb;
        //        else Bridge[ii][jj][kk] -= 2;
        //        if (((ii == 0) || (ii == Size - 1)) && ((jj == 0) || (jj == Size - 1))) Bridge[ii][jj][kk] /= 2; // /=4
        //        if (Bridge[ii][jj][kk] > 68) Bridge[ii][jj][kk] = 68; //66

        //        if (Fld[ii][jj] == cc)
        //        {
        //            if (mm < Pot[ii][jj][kk])
        //            {
        //                Pot[ii][jj][kk] = mm;
        //                SetUpd(ii + 1, jj, cc);
        //                SetUpd(ii, jj + 1, cc);
        //                SetUpd(ii - 1, jj + 1, cc);
        //                SetUpd(ii - 1, jj, cc);
        //                SetUpd(ii, jj - 1, cc);
        //                SetUpd(ii + 1, jj - 1, cc);
        //                return (1);
        //            }
        //            return (0);
        //        }

        //        if (mm + dd < Pot[ii][jj][kk])
        //        {
        //            Pot[ii][jj][kk] = mm + dd;
        //            SetUpd(ii + 1, jj, cc);
        //            SetUpd(ii, jj + 1, cc);
        //            SetUpd(ii - 1, jj + 1, cc);
        //            SetUpd(ii - 1, jj, cc);
        //            SetUpd(ii, jj - 1, cc);
        //            SetUpd(ii + 1, jj - 1, cc);
        //            return (1);
        //        }

        //        return (0);
    }


    private void PotVal(int ii, int jj, int kk, int cc)
    {
        //        if (ii < 0) return (30000);
        //        if (jj < 0) return (30000);
        //        if (ii >= Size) return (30000);
        //        if (jj >= Size) return (30000);
        //        if (Fld[ii][jj] == 0) return (Pot[ii][jj][kk]);
        //        if (Fld[ii][jj] == -cc) return (30000);
        //        return (Pot[ii][jj][kk] - 30000);
    }


    private void SetUpd(int ii, int jj, int cc)
    {
        //        if (ii < 0) return;
        //        if (jj < 0) return;
        //        if (ii >= Size) return;
        //        if (jj >= Size) return;
        //        Upd[ii][jj] = true;
    }


    private void Clicked(int ii, int jj)
    {
        //        if (IsOver) return;
        //        if ((IsRunning) || (IsBlinking)) { LastEvent += "Clicked(" + ii + "," + jj + ");"; return; }
        //        if (Fld[ii][jj] != 0)
        //        {
        //            if ((MoveCount == 1) && (window.document.OptionsForm.Swap.checked)) MakeMove(ii, jj, false);
        //                return;
        //                }
        //            if (!IsPlayer[(MoveCount + Start0 + 1) % 2]) return;
        //            MakeMove(ii, jj, true);
        //            window.document.OptionsForm.HelpButton.focus();
        //            window.document.OptionsForm.HelpButton.blur();
    }


    private void RefreshPic(int ii, int jj)
    {
        //            window.document.images[ImgNum[ii][jj]].src = Pic[1 + Fld[ii][jj]].src;
        //            if (MoveCount < 10)
        //                window.document.OptionsForm.Moves.value = " " + MoveCount + " ";
        //            else
        //                window.document.OptionsForm.Moves.value = MoveCount;
    }


    private void RefreshScreen()
    {
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                for (jj = 0; jj < Size; jj++)
        //                    document.images[ImgNum[ii][jj]].src = Pic[1 + Fld[ii][jj]].src;
        //            }
        //            if (MoveCount < 10)
        //                window.document.OptionsForm.Moves.value = " " + MoveCount + " ";
        //            else
        //                window.document.OptionsForm.Moves.value = MoveCount;
    }


    private void ShowHelp()
    {
        //            alert("Hex is a board game for two players. It was" +
        //              "\nindependently invented by Piet Hein in 1942" +
        //              "\nand John Nash in 1948 and became popular" +
        //              "\nafter 1950 under the name Hex." +
        //              "\nHex is most commonly played on a board with" +
        //              "\n11x11 cells, but it can also be played on a" +
        //              "\nboard of another size. The red player trys" +
        //              "\nto connect the two red borders with a chain" +
        //              "\nof red cells by coloring empty cells red," +
        //              "\nwhile the blue player trys the same with the" +
        //              "\nblue borders." +
        //              "\nThe game can never end with a draw:" +
        //              "\nWhen all cells have been colored, there must" +
        //              "\nexists either a red chain or a blue chain." +
        //              "\nThe player who moves first has a big advantage." +
        //              "\nIn order to compense this, there is often used" +
        //              "\nthe so-called 'swap rule': After the first move," +
        //              "\nthe second player is allowed to swap the sides." +
        //              "\nIn order to apply the swap rule click again on" +
        //              "\nthe cell which was selected in the first move." +
        //              "\nGood luck!");
    }


    private void GetBoardTable()
    {
        //            var ii, jj, kk = 0, tt = "<table border cellpadding=10 cellspacing=0 bgcolor=#ffffff><tr><td background='hex_bg" + Size + ".gif' align=center><font size=1>";
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<IMG src=\"hex_t.gif\" border=0 onMouseDown=\"Clicked(" + (ii - jj) + "," + jj + ")\" title='" + String.fromCharCode(65 + jj) + (ii - jj + 1) + "' alt='" + String.fromCharCode(65 + jj) + (ii - jj + 1) + "'>";
        //                    ImgNum[ii - jj][jj] = kk++;
        //                }
        //                tt += "</nobr><br>";
        //            }
        //            for (ii = Size - 2; ii >= 0; ii--)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<IMG src=\"hex_t.gif\" border=0 onMouseDown=\"Clicked(" + (Size - 1 - jj) + "," + (Size - 1 - ii + jj) + ")\" title='" + String.fromCharCode(65 + Size - 1 - ii + jj) + (Size - jj) + "' alt='" + String.fromCharCode(65 + Size - 1 - ii + jj) + (Size - jj) + "'>";
        //                    ImgNum[Size - 1 - jj][Size - 1 - ii + jj] = kk++;
        //                }
        //                tt += "</nobr><br>";
        //            }
        //            tt += "</font></td></tr></table>";
        //            return (tt);
    }


    private void GetAITable()
    {
        //            var ii, jj, tt = "<table border=1 cellpadding=4 cellspacing=0 bgcolor=#ffffff><tr><td align=center bgcolor='#ccccff' class='AI'>";
        //
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot0" + (ii - jj) + "_" + jj + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }

        //            for (ii = Size - 2; ii >= 0; ii--)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot0" + (Size - 1 - jj) + "_" + (Size - 1 - ii + jj) + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }

        //            tt += "</td><td align=center bgcolor='#ffcccc' class='AI'>";
        //
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot2" + (ii - jj) + "_" + jj + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }
        //
        //            for (ii = Size - 2; ii >= 0; ii--)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot2" + (Size - 1 - jj) + "_" + (Size - 1 - ii + jj) + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }
        //
        //            tt += "</td></tr><tr><td align=center bgcolor='#ffcccc' class='AI'>";
        //
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot3" + (ii - jj) + "_" + jj + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }

        //            for (ii = Size - 2; ii >= 0; ii--)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot3" + (Size - 1 - jj) + "_" + (Size - 1 - ii + jj) + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }

        //            tt += "</td><td align=center bgcolor='#ccccff' class='AI'>";
        //
        //            for (ii = 0; ii < Size; ii++)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot1" + (ii - jj) + "_" + jj + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }
        //
        //            for (ii = Size - 2; ii >= 0; ii--)
        //            {
        //                tt += "<nobr>";
        //                for (jj = 0; jj <= ii; jj++)
        //                {
        //                    tt += "<span id='Pot1" + (Size - 1 - jj) + "_" + (Size - 1 - ii + jj) + "'>&nbsp;&nbsp;&nbsp;&nbsp;</span>";
        //                }
        //                tt += "</nobr><br>";
        //            }

        //            tt += "</td></tr></table>";

        //            return (tt);
    }


} // end of class
