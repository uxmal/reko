;;; Segment LowMem (00000000)
00000000 00 00 00 00 00 00 00 00                         ........        
BusErrVct		; 00000008
	dd	0x00000000
0000000C                                     00 00 00 00             ....
00000010 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
MonkeyLives		; 00000100
	dw	0x0000
ScrVRes		; 00000102
	dw	0x0000
ScrHRes		; 00000104
	dw	0x0000
ScreenRow		; 00000106
	dw	0x0000
MemTop		; 00000108
	dd	0x00000000
BufPtr		; 0000010C
	dd	0x00000000
StkLowPt		; 00000110
	dd	0x00000000
HeapEnd		; 00000114
	dd	0x00000000
TheZone		; 00000118
	dd	0x00000000
UTableBase		; 0000011C
	dd	0x00000000
MacJmp		; 00000120
	dd	0x00000000
DskRtnAdr		; 00000124
	dd	0x00000000
PollRtnAddr		; 00000128
	dd	0x00000000
DskVerify		; 0000012C
	db	0x00
LoadTrap		; 0000012D
	db	0x00
MmInOK		; 0000012E
	db	0x00
CPUFlag		; 0000012F
	db	0x00
ApplLimit		; 00000130
	dd	0x00000000
SonyVars		; 00000134
	dd	0x00000000
PWMValue		; 00000138
	dw	0x0000
PollStack		; 0000013A
	dd	0x00000000
PollProc		; 0000013E
	dd	0x00000000
DskErr		; 00000142
	dw	0x0000
SysEvtMask		; 00000144
	dw	0x0000
SysEvtBuf		; 00000146
	dd	0x00000000
EventQueue		; 0000014A
		dw	0x0000
	dw	0x0000
	dd	0x00000000
	dd	0x00000000
	dd	0x00000000
SysVersion		; 0000015A
	dw	0x0000
SEvtEnb		; 0000015C
	db	0x00
DSWndUpdate		; 0000015D
	db	0x00
FontFlag		; 0000015E
	db	0x00
IntFlag		; 0000015F
	db	0x00
VBLQueue		; 00000160
		dw	0x0000
	dw	0x0000
	dd	0x00000000
	dd	0x00000000
	dd	0x00000000
00000170 00 00                                           ..              
MBState		; 00000172
	db	0x00
Tocks		; 00000173
	db	0x00
KeyMapLM		; 00000174
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
KeypadMap		; 0000017C
	dd	0x00000000
00000180 00 00 00 00                                     ....            
KeyLast		; 00000184
	dw	0x0000
KeyTime		; 00000186
	dd	0x00000000
KeyRepTime		; 0000018A
	dd	0x00000000
KeyThresh		; 0000018E
	dw	0x0000
KeyRepThresh		; 00000190
	dw	0x0000
Lvl1DT		; 00000192
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
Lvl2DT		; 000001B2
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
UnitNtryCnt		; 000001D2
	dw	0x0000
VIA		; 000001D4
	dd	0x00000000
SCCRd		; 000001D8
	dd	0x00000000
SCCWr		; 000001DC
	dd	0x00000000
IWM		; 000001E0
	dd	0x00000000
Scratch20		; 000001E4
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
SPValid		; 000001F8
	db	0x00
SPATalkA		; 000001F9
	db	0x00
SPATalkB		; 000001FA
	db	0x00
SPConfig		; 000001FB
	db	0x00
SPPortA		; 000001FC
	dw	0x0000
SPPortB		; 000001FE
	dw	0x0000
SPAlarm		; 00000200
	dd	0x00000000
SPFont		; 00000204
	dw	0x0000
SPKbd		; 00000206
	db	0x00
SPPrint		; 00000207
	db	0x00
SPVolCtl		; 00000208
	db	0x00
SPClikCaret		; 00000209
	db	0x00
SPMisc1		; 0000020A
	db	0x00
SPMisc2		; 0000020B
	db	0x00
TimeLM		; 0000020C
	dd	0x00000000
BootDrive		; 00000210
	dw	0x0000
JShell		; 00000212
	dw	0x0000
SFSaveDisk		; 00000214
	dw	0x0000
HiKeyLast		; 00000216
	dw	0x0000
KbdLast		; 00000218
	db	0x00
00000219                            00                            .      
JKybdTask		; 0000021A
	dd	0x00000000
KbdType		; 0000021E
	db	0x00
AlarmState		; 0000021F
	db	0x00
MemErr		; 00000220
	dw	0x0000
00000222       00 00 00 00 00 00 00 00 00 00 00 00 00 00   ..............
00000230 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
00000250 00 00 00 00 00 00 00 00 00 00 00 00 00 00       ..............  
FlEvtMask		; 0000025E
	dw	0x0000
SdVolume		; 00000260
	db	0x00
SdEnable		; 00000261
	db	0x00
SoundPtr		; 00000262
	dd	0x00000000
SoundBase		; 00000266
	dd	0x00000000
SoundVBL		; 0000026A
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
SoundDCE		; 0000027A
	dd	0x00000000
SoundActive		; 0000027E
	db	0x00
SoundLevel		; 0000027F
	db	0x00
CurPitch		; 00000280
	dw	0x0000
SoundLast		; 00000282
	dd	0x00000000
SwitcherTPtr		; 00000286
	dd	0x00000000
0000028A                               00 00 00 00                 ....  
ROM85		; 0000028E
	dw	0x0000
PortAUse		; 00000290
	db	0x00
PortBUse		; 00000291
	db	0x00
00000292       00 00 00 00 00 00 00 00                     ........      
JGNEFilter		; 0000029A
	dd	0x00000000
Key1Trans		; 0000029E
	dd	0x00000000
Key2Trans		; 000002A2
	dd	0x00000000
SysZone		; 000002A6
	dd	0x00000000
ApplZone		; 000002AA
	dd	0x00000000
ROMBase		; 000002AE
	dd	0x00000000
RAMBase		; 000002B2
	dd	0x00000000
ExpandMem		; 000002B6
	dd	0x00000000
DSAlertTab		; 000002BA
	dd	0x00000000
ExtStsDT		; 000002BE
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
SCCASts		; 000002CE
	db	0x00
SCCBSts		; 000002CF
	db	0x00
000002D0 00 00 00 00 00 00 00 00                         ........        
ABusVars		; 000002D8
	dd	0x00000000
ABusDCE		; 000002DC
	dd	0x00000000
FinderName		; 000002E0
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
DoubleTime		; 000002F0
	dd	0x00000000
CaretTime		; 000002F4
	dd	0x00000000
ScrDmpEnb		; 000002F8
	db	0x00
ScrDmpType		; 000002F9
	db	0x00
000002FA                               00 00                       ..    
BufTgFNum		; 000002FC
	dd	0x00000000
BufTgFFlg		; 00000300
	dw	0x0000
BufTgFBkNum		; 00000302
	dw	0x0000
BufTgDate		; 00000304
	dd	0x00000000
DrvQHdr		; 00000308
		dw	0x0000
	dw	0x0000
	dd	0x00000000
	dd	0x00000000
	dd	0x00000000
00000318                         00 00                           ..      
Lo3Bytes		; 0000031A
	dd	0x00000000
MinStack		; 0000031E
	dd	0x00000000
DefltStack		; 00000322
	dd	0x00000000
MMDefFlags		; 00000326
	dw	0x0000
GZRootHnd		; 00000328
	dd	0x00000000
GZRootPtr		; 0000032C
	dd	0x00000000
GZMoveHnd		; 00000330
	dd	0x00000000
DSDrawProc		; 00000334
	dd	0x00000000
EjectNotify		; 00000338
	dd	0x00000000
IAZNotify		; 0000033C
	dd	0x00000000
CurDB		; 00000340
	dw	0x0000
NxtDB		; 00000342
	dw	0x0000
MaxDB		; 00000344
	dw	0x0000
FlushOnly		; 00000346
	db	0x00
RegRsrc		; 00000347
	db	0x00
FLckUnlck		; 00000348
	db	0x00
FrcSync		; 00000349
	db	0x00
NewMount		; 0000034A
	db	0x00
NoEject		; 0000034B
	db	0x00
DrMstrBlk		; 0000034C
	dw	0x0000
FCBSPtr		; 0000034E
	dd	0x00000000
DefVCBPtr		; 00000352
	dd	0x00000000
VCBQHdr		; 00000356
		dw	0x0000
	dw	0x0000
	dd	0x00000000
	dd	0x00000000
	dd	0x00000000
00000366                   00 00 00 00                         ....      
HFSStkTop		; 0000036A
	dd	0x00000000
HFSStkPtr		; 0000036E
	dd	0x00000000
WDCBsPtr		; 00000372
	dd	0x00000000
HFSFlags		; 00000376
	db	0x00
CacheFlag		; 00000377
	db	0x00
SysBMCPtr		; 00000378
	dd	0x00000000
SysVolCPtr		; 0000037C
	dd	0x00000000
SysCtlCPtr		; 00000380
	dd	0x00000000
DefVRefNum		; 00000384
	dw	0x0000
PMSPPtr		; 00000386
	dd	0x00000000
0000038A                               00 00 00 00 00 00           ......
00000390 00 00                                           ..              
HFSDSErr		; 00000392
	dw	0x0000
00000394             00 00 00 00                             ....        
CurDirStore		; 00000398
	dd	0x00000000
CacheCom		; 0000039C
	dd	0x00000000
000003A0 00 00                                           ..              
ErCode		; 000003A2
	dw	0x0000
000003A4             00 00 00 00 00 00 00 00 00 00 00 00     ............
000003B0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
000003D0 00 00 00 00 00 00                               ......          
FSTemp8		; 000003D6
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
FSIOErr		; 000003DE
	dw	0x0000
000003E0 00 00                                           ..              
FSQueueHook		; 000003E2
	dd	0x00000000
ExtFSHook		; 000003E6
	dd	0x00000000
DskSwtchHook		; 000003EA
	dd	0x00000000
ReqstVol		; 000003EE
	dd	0x00000000
ToExtFS		; 000003F2
	dd	0x00000000
FSFCBLen		; 000003F6
	dw	0x0000
DSAlertRect		; 000003F8
		db	0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
OSDispTable		; 00000400
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
JHideCursor		; 00000800
	dd	0x00000000
JShowCursor		; 00000804
	dd	0x00000000
JShieldCursor		; 00000808
	dd	0x00000000
JScrnAddr		; 0000080C
	dd	0x00000000
JScrnSize		; 00000810
	dd	0x00000000
JInitCrsr		; 00000814
	dd	0x00000000
JSetCrsr		; 00000818
	dd	0x00000000
JCrsrObscure		; 0000081C
	dd	0x00000000
JUpdateProc		; 00000820
	dd	0x00000000
ScrnBase		; 00000824
	dd	0x00000000
MTemp		; 00000828
		db	0x00, 0x00, 0x00, 0x00
RawMouse		; 0000082C
		db	0x00, 0x00, 0x00, 0x00
Mouse		; 00000830
		db	0x00, 0x00, 0x00, 0x00
CrsrPin		; 00000834
		db	0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
CrsrRect		; 0000083C
		db	0x00, 0x00, 0x00, 0x00
	db	0x00, 0x00, 0x00, 0x00
TheCrsr		; 00000844
		dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
	dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
		db	0x00, 0x00, 0x00, 0x00
CrsrAddr		; 00000888
	dd	0x00000000
JAllocCrsr		; 0000088C
	dd	0x00000000
JSetCCrsr		; 00000890
	dd	0x00000000
JOpcodeProc		; 00000894
	dd	0x00000000
CrsrBase		; 00000898
	dd	0x00000000
CrsrDevice		; 0000089C
	dd	0x00000000
SrcDevice		; 000008A0
	dd	0x00000000
MainDevice		; 000008A4
	dd	0x00000000
DeviceList		; 000008A8
	dd	0x00000000
CrsrRow		; 000008AC
	dw	0x0000
000008AE                                           00 00               ..
QDColors		; 000008B0
	dd	0x00000000
000008B4             00 00 00 00 00 00 00 00 00 00 00 00     ............
000008C0 00 00 00 00 00 00 00 00 00 00 00 00             ............    
CrsrVis		; 000008CC
	db	0x00
CrsrBusy		; 000008CD
	db	0x00
CrsrNew		; 000008CE
	db	0x00
CrsrCouple		; 000008CF
	db	0x00
CrsrState		; 000008D0
	dw	0x0000
CrsrObscure		; 000008D2
	db	0x00
CrsrScale		; 000008D3
	db	0x00
000008D4             00 00                                   ..          
MouseMask		; 000008D6
	dd	0x00000000
MouseOffset		; 000008DA
	dd	0x00000000
JournalFlag		; 000008DE
	dw	0x0000
JSwapFont		; 000008E0
	dd	0x00000000
WidthListHand		; 000008E4
	dd	0x00000000
JournalRef		; 000008E8
	dw	0x0000
000008EA                               00 00                       ..    
CrsrThresh		; 000008EC
	dw	0x0000
JCrsrTask		; 000008EE
	dd	0x00000000
WWExist		; 000008F2
	db	0x00
QDExist		; 000008F3
	db	0x00
JFetch		; 000008F4
	dd	0x00000000
JStash		; 000008F8
	dd	0x00000000
JIODone		; 000008FC
	dd	0x00000000
CurApRefNum		; 00000900
	dw	0x0000
LaunchFlag		; 00000902
	db	0x00
00000903          00                                        .            
CurrentA5		; 00000904
	dd	0x00000000
CurStackBase		; 00000908
	dd	0x00000000
0000090C                                     00 00 00 00             ....
CurApName		; 00000910
	db	0x00
00000911    00 00 00 00 00 00 00 00 00 00 00 00 00 00 00  ...............
00000920 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
SaveSegHandle		; 00000930
	dd	0x00000000
CurJTOffset		; 00000934
	dw	0x0000
CurPageOption		; 00000936
	dw	0x0000
HiliteMode		; 00000938
	db	0x00
00000939                            00                            .      
LoaderPBlock		; 0000093A
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
PrintErr		; 00000944
	dw	0x0000
00000946                   00 00 00 00 00 00 00 00 00 00       ..........
00000950 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
ScrapSize		; 00000960
	dd	0x00000000
ScrapHandle		; 00000964
	dd	0x00000000
ScrapCount		; 00000968
	dw	0x0000
ScrapState		; 0000096A
	dw	0x0000
ScrapName		; 0000096C
	dd	0x00000000
ScrapTag		; 00000970
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
RomFont0		; 00000980
	dd	0x00000000
ApFontID		; 00000984
	dw	0x0000
GotStrike		; 00000986
	db	0x00
FMDefaultSize		; 00000987
	db	0x00
CurFMFamily		; 00000988
	dw	0x0000
CurFMSize		; 0000098A
	dw	0x0000
CurFMFace		; 0000098C
	db	0x00
CurFMNeedBits		; 0000098D
	db	0x00
CurFMDevice		; 0000098E
	dw	0x0000
CurFMNumer		; 00000990
		db	0x00, 0x00, 0x00, 0x00
CurFMDenom		; 00000994
		db	0x00, 0x00, 0x00, 0x00
FOutError		; 00000998
	dw	0x0000
TFOutFontHandle		; 0000099A
	dd	0x00000000
FOutBold		; 0000099E
	db	0x00
FOutItalic		; 0000099F
	db	0x00
FOutULOffset		; 000009A0
	db	0x00
FOutULShadow		; 000009A1
	db	0x00
FOutULThick		; 000009A2
	db	0x00
FOutShadow		; 000009A3
	db	0x00
FOutExtra		; 000009A4
	db	0x00
FOutAscent		; 000009A5
	db	0x00
FOutDescent		; 000009A6
	db	0x00
FOutWidMax		; 000009A7
	db	0x00
FOutLeading		; 000009A8
	db	0x00
FOutUnused		; 000009A9
	db	0x00
FOutNumer		; 000009AA
		db	0x00, 0x00, 0x00, 0x00
FOutDenom		; 000009AE
		db	0x00, 0x00
	db	0x00, 0x00
FMDotsPerInch		; 000009B2
	dd	0x00000000
FMStyleTab		; 000009B6
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
ToolScratch		; 000009CE
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
WindowList		; 000009D6
	dd	0x00000000
SaveUpdate		; 000009DA
	dw	0x0000
PaintWhite		; 000009DC
	dw	0x0000
WMgrPort		; 000009DE
	dd	0x00000000
DeskPort		; 000009E2
	dd	0x00000000
OldStructure		; 000009E6
	dd	0x00000000
OldContent		; 000009EA
	dd	0x00000000
GrayRgn		; 000009EE
	dd	0x00000000
SaveVisRgn		; 000009F2
	dd	0x00000000
DragHook		; 000009F6
	dd	0x00000000
Scratch8		; 000009FA
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
OneOne		; 00000A02
	dd	0x00000000
MinusOne		; 00000A06
	dd	0x00000000
TopMenuItem		; 00000A0A
	dw	0x0000
AtMenuBottom		; 00000A0C
	dw	0x0000
IconBitmap		; 00000A0E
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
MenuList		; 00000A1C
	dd	0x00000000
MBarEnable		; 00000A20
	dw	0x0000
CurDeKind		; 00000A22
	dw	0x0000
MenuFlash		; 00000A24
	dw	0x0000
TheMenu		; 00000A26
	dw	0x0000
SavedHandle		; 00000A28
	dd	0x00000000
MBarHook		; 00000A2C
	dd	0x00000000
MenuHook		; 00000A30
	dd	0x00000000
DragPattern		; 00000A34
		dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
dw	0x0000
DragFlag		; 00000A44
	dw	0x0000
CurDragAction		; 00000A46
	dd	0x00000000
FPState		; 00000A4A
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
TopMapHndl		; 00000A50
	dd	0x00000000
SysMapHndl		; 00000A54
	dd	0x00000000
SysMap		; 00000A58
	dw	0x0000
CurMap		; 00000A5A
	dw	0x0000
ResReadOnly		; 00000A5C
	dw	0x0000
ResLoad		; 00000A5E
	dw	0x0000
ResErr		; 00000A60
	dw	0x0000
TaskLock		; 00000A62
	db	0x00
FScaleDisable		; 00000A63
	db	0x00
CurActivate		; 00000A64
	dd	0x00000000
CurDeactive		; 00000A68
	dd	0x00000000
DeskHook		; 00000A6C
	dd	0x00000000
TEDoText		; 00000A70
	dd	0x00000000
TERecal		; 00000A74
	dd	0x00000000
ApplScratch		; 00000A78
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
GhostWindow		; 00000A84
	dd	0x00000000
CloseOrnHook		; 00000A88
	dd	0x00000000
ResumeProc		; 00000A8C
	dd	0x00000000
SaveProc		; 00000A90
	dd	0x00000000
SaveSP		; 00000A94
	dd	0x00000000
ANumber		; 00000A98
	dw	0x0000
ACount		; 00000A9A
	dw	0x0000
DABeeper		; 00000A9C
	dd	0x00000000
DAStrings		; 00000AA0
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
TEScrpLength		; 00000AB0
	dd	0x00000000
TEScrpHandle		; 00000AB4
	dd	0x00000000
AppPacks		; 00000AB8
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
SysResName		; 00000AD8
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
AppParmHandle		; 00000AEC
	dd	0x00000000
DSErrCode		; 00000AF0
	dw	0x0000
ResErrProc		; 00000AF2
	dd	0x00000000
TEWdBreak		; 00000AF6
	dd	0x00000000
DlgFont		; 00000AFA
	dw	0x0000
00000AFC                                     00 00 00 00             ....
TrapAgain		; 00000B00
	dd	0x00000000
KeyMVars		; 00000B04
	dw	0x0000
ROMMapHndl		; 00000B06
	dd	0x00000000
PWMBuf1		; 00000B0A
	dd	0x00000000
BootMask		; 00000B0E
	dw	0x0000
WidthPtr		; 00000B10
	dd	0x00000000
AtalkHk1		; 00000B14
	dd	0x00000000
AtalkHk2		; 00000B18
	dd	0x00000000
00000B1C                                     00 00 00 00             ....
00000B20 00 00                                           ..              
HWCfgFlags		; 00000B22
	dw	0x0000
00000B24             00 00 00 00 00 00                       ......      
WidthTabHandle		; 00000B2A
	dd	0x00000000
00000B2E                                           00 00               ..
00000B30 00 00 00 00                                     ....            
BtDskRfn		; 00000B34
	dw	0x0000
BootTmp8		; 00000B36
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
00000B3E                                           00                  . 
T1Arbitrate		; 00000B3F
	db	0x00
00000B40 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
00000B50 00 00 00 00                                     ....            
MenuDisable		; 00000B54
	dd	0x00000000
00000B58                         00 00 00 00 00 00 00 00         ........
00000B60 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
00000B90 00 00 00 00 00 00 00 00 00 00 00 00 00 00       ..............  
RomMapInsert		; 00000B9E
	db	0x00
TmpResLoad		; 00000B9F
	db	0x00
IntlSpec		; 00000BA0
	dd	0x00000000
00000BA4             00                                      .           
WordRedraw		; 00000BA5
	db	0x00
SysFontFam		; 00000BA6
	dw	0x0000
SysFontSize		; 00000BA8
	dw	0x0000
MBarHeight		; 00000BAA
	dw	0x0000
TESysJust		; 00000BAC
	dw	0x0000
HiHeapMark		; 00000BAE
	dd	0x00000000
SegHiEnable		; 00000BB2
	db	0x00
00000BB3          00                                        .            
CommToolboxGlobals		; 00000BB4
	dd	0x00000000
00000BB8                         00 00 00 00 00 00 00 00         ........
00000BC0 00 00                                           ..              
LastFOND		; 00000BC2
	dd	0x00000000
00000BC6                   00 00 00 00 00 00 00 00 00 00       ..........
00000BD0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
00000BF0 00 00 00 00                                     ....            
FractEnable		; 00000BF4
	db	0x00
00000BF5                00 00 00 00 00 00 00 00 00 00 00      ...........
SCSIBase		; 00000C00
	dd	0x00000000
SCSIDMA		; 00000C04
	dd	0x00000000
SCSIHsk		; 00000C08
	dd	0x00000000
SCSIGlobals		; 00000C0C
	dd	0x00000000
RGBBlack		; 00000C10
		dw	0x0000
	dw	0x0000
	dw	0x0000
RGBWhite		; 00000C16
		dw	0x0000
	dw	0x0000
	dw	0x0000
00000C1C                                     00 00 00 00             ....
RowBits		; 00000C20
	dw	0x0000
ColLines		; 00000C22
	dw	0x0000
ScreenBytes		; 00000C24
	dd	0x00000000
00000C28                         00 00 00 00                     ....    
NMIFlag		; 00000C2C
	db	0x00
VidType		; 00000C2D
	db	0x00
VidMode		; 00000C2E
	db	0x00
SCSIPoll		; 00000C2F
	db	0x00
SEVarBase		; 00000C30
	db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
db	0x00
MMUFlags		; 00000CB0
	db	0x00
MMUType		; 00000CB1
	db	0x00
MMU32bit		; 00000CB2
	db	0x00
MMUFluff		; 00000CB3
	db	0x00
MMUTbl		; 00000CB4
	dd	0x00000000
MMUTblSize		; 00000CB8
	dd	0x00000000
SInfoPtr		; 00000CBC
	dd	0x00000000
ASCBase		; 00000CC0
	dd	0x00000000
SMGlobals		; 00000CC4
	dd	0x00000000
TheGDevice		; 00000CC8
	dd	0x00000000
CQDGlobals		; 00000CCC
	dd	0x00000000
AuxWinHead		; 00000CD0
	dd	0x00000000
00000CD4             00 00 00 00 00 00 00 00 00 00 00 00     ............
00000CE0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
00000CF0 00 00 00 00 00 00 00 00                         ........        
ADBBase		; 00000CF8
	dd	0x00000000
WarmStart		; 00000CFC
	dd	0x00000000
TimeDBRA		; 00000D00
	dw	0x0000
TimeSCCDB		; 00000D02
	dw	0x0000
SlotQDT		; 00000D04
	dd	0x00000000
SlotPrTbl		; 00000D08
	dd	0x00000000
SlotVBLQ		; 00000D0C
	dd	0x00000000
ScrnVBLPtr		; 00000D10
	dd	0x00000000
SlotTICKS		; 00000D14
	dd	0x00000000
00000D18                         00 00 00 00 00 00 00 00         ........
TableSeed		; 00000D20
	dd	0x00000000
SRsrcTblPtr		; 00000D24
	dd	0x00000000
JVBLTask		; 00000D28
	dd	0x00000000
WMgrCPort		; 00000D2C
	dd	0x00000000
VertRRate		; 00000D30
	dw	0x0000
SynListHandle		; 00000D32
	dd	0x00000000
00000D36                   00 00 00 00 00 00 00 00 00 00       ..........
00000D40 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
MenuCInfo		; 00000D50
	dd	0x00000000
00000D54             00 00 00 00 00 00 00 00 00 00 00 00     ............
ChunkyDepth		; 00000D60
	dw	0x0000
CrsrPtr		; 00000D62
	dd	0x00000000
PortList		; 00000D66
	dd	0x00000000
MickeyBytes		; 00000D6A
	dd	0x00000000
QDErrLM		; 00000D6E
	dw	0x0000
VIA2DT		; 00000D70
	dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
dd	0x00000000
SInitFlags		; 00000D90
	dw	0x0000
DTQFlags		; 00000D92
	dw	0x0000
DTskQHdr		; 00000D94
	dd	0x00000000
DTskQTail		; 00000D98
	dd	0x00000000
JDTInstall		; 00000D9C
	dd	0x00000000
HiliteRGB		; 00000DA0
		dw	0x0000
	dw	0x0000
	dw	0x0000
TimeSCSIDB		; 00000DA6
	dw	0x0000
DSCtrAdj		; 00000DA8
	dd	0x00000000
IconTLAddr		; 00000DAC
	dd	0x00000000
VideoInfoOK		; 00000DB0
	dd	0x00000000
EndSRTPtr		; 00000DB4
	dd	0x00000000
SDMJmpTblPtr		; 00000DB8
	dd	0x00000000
JSwapMMU		; 00000DBC
	dd	0x00000000
SdmBusErr		; 00000DC0
	dd	0x00000000
LastTxGDevice		; 00000DC4
	dd	0x00000000
00000DC8                         00 00 00 00 00 00 00 00         ........
00000DD0 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ................
; ...
