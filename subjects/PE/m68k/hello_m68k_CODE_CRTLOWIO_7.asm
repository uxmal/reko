;;; Segment CODE:CRTLOWIO#7 (00002F28)

;; fn00002F28: 00002F28
;;   Called from:
;;     000015F8 (in fn000015E8)
;;     00001F0A (in fn00001E94)
fn00002F28 proc
	link	a6,#$0000
	move.l	$0008(a6),d0
	cmp.l	-$06AC(a5),d0
	bcs	$00002F3C

l00002F36:
	moveq	#$00,d0
	unlk	a6
	rts

l00002F3C:
	lea	-$06A8(a5),a0
	move.b	(a0,d0),d0
	andi.b	#$40,d0
	extb.l	d0
	unlk	a6
	rts
00002F4E                                           00 00               ..

;; fn00002F50: 00002F50
;;   Called from:
;;     00001D64 (in fn00001D24)
fn00002F50 proc
	link	a6,#$FFB0
	move.l	d3,-(a7)
	move.l	$0008(a6),d3
	cmp.l	-$06AC(a5),d3
	bcc	$00002FF8

l00002F62:
	lea	-$06A8(a5),a0
	move.b	(a0,d3),d0
	btst.w	#$0000,d0
	beq	$00002FF8

l00002F72:
	btst.w	#$0006,d0
	bne	$00002FF0

l00002F78:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l00002F80:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$00002F80

l00002F8C:
	lea	-$0668(a5),a0
	move.w	($02,a0,d3*4),-$0038(a6)
	lea	-$0050(a6),a0
	illegal	#$A045
	ext.l	d0
	beq	$00002FB0

l00002FA0:
	moveq	#$05,d0
	move.l	d0,-$06C4(a5)
	moveq	#-$01,d0
	move.l	(a7)+,d3
	unlk	a6
	rts
00002FAE                                           4E 71               Nq

l00002FB0:
	lea	-$0050(a6),a0
	moveq	#$04,d1

l00002FB6:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$00002FB6

l00002FC2:
	lea	-$02C0(a5),a0
	move.w	(a0,d3*2),-$003A(a6)
	lea	-$0050(a6),a0
	illegal	#$A013
	tst.w	d0
	beq	$00002FE8

l00002FD6:
	move.l	d0,-(a7)
	jsr.l	$00AA(a5)
	addq.w	#$04,a7
	moveq	#-$01,d0
	move.l	(a7)+,d3
	unlk	a6
	rts
00002FE6                   4E 71                               Nq        

l00002FE8:
	moveq	#$00,d0
	move.l	(a7)+,d3
	unlk	a6
	rts

l00002FF0:
	moveq	#$00,d0
	move.l	(a7)+,d3
	unlk	a6
	rts

l00002FF8:
	moveq	#$09,d0
	move.l	d0,-$06C4(a5)
	moveq	#$00,d0
	move.l	d0,-$06C0(a5)
	moveq	#-$01,d0
	move.l	(a7)+,d3
	unlk	a6
	rts

;; fn0000300C: 0000300C
;;   Called from:
;;     00001DB6 (in fn00001D80)
;;     00001F48 (in fn00001E94)
;;     00001FA4 (in fn00001E94)
;;     00002486 (in fn0000243C)
fn0000300C proc
	link	a6,#$FFB0
	move.l	a2,-(a7)
	move.l	$0008(a6),d1
	cmp.l	-$06AC(a5),d1
	bcc	$000030E0

l0000301E:
	lea	-$06A8(a5),a0
	move.b	(a0,d1),d0
	btst.w	#$0000,d0
	beq	$000030E0

l0000302E:
	btst.w	#$0004,d0
	bne	$000030E0

l00003036:
	btst.w	#$0006,d0
	lea	-$0668(a5),a0
	beq	$0000308C

l00003040:
	movea.l	(a0,d1*4),a2
	move.l	$0010(a6),$000C(a2)
	move.l	$000C(a6),$0010(a2)
	move.l	a2,-(a7)
	movea.l	$0004(a2),a0
	movea.l	$0010(a0),a0
	jsr.l	(a0)
	addq.w	#$04,a7
	tst.w	d0
	beq	$00003078

l00003062:
	move.w	$0002(a2),d0
	move.l	-$0050(a6),d1
	tst.w	d0
	bne	$000030D0

l0000306E:
	move.l	d1,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts
00003076                   4E 71                               Nq        

l00003078:
	move.l	$0010(a6),d1
	sub.l	$000C(a2),d1
	tst.w	d0
	bne	$000030D0

l00003084:
	move.l	d1,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts

l0000308C:
	move.w	($02,a0,d1*4),-$0038(a6)
	move.l	$000C(a6),-$0030(a6)
	move.l	$0010(a6),-$002C(a6)
	moveq	#$00,d2
	move.l	d2,-$0022(a6)
	btst.w	#$0005,d0
	beq	$000030B4

l000030AA:
	move.w	#$0002,-$0024(a6)
	bra	$000030B8
000030B2       4E 71                                       Nq            

l000030B4:
	clr.w	-$0024(a6)

l000030B8:
	lea	-$0050(a6),a0
	illegal	#$A003
	move.l	-$0028(a6),d1
	tst.w	d0
	bne	$000030D0

l000030C6:
	move.l	d1,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts
000030CE                                           4E 71               Nq

l000030D0:
	move.l	d0,-(a7)
	jsr.l	$00AA(a5)
	addq.w	#$04,a7
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts

l000030E0:
	moveq	#$09,d2
	move.l	d2,-$06C4(a5)
	moveq	#$00,d1
	move.l	d1,-$06C0(a5)
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts

;; fn000030F4: 000030F4
;;   Called from:
;;     00001F82 (in fn00001E94)
fn000030F4 proc
	link	a6,#$FFB0
	movem.l	d3-d4/a2,-(a7)
	move.l	$0008(a6),d3
	cmp.l	-$06AC(a5),d3
	bcc	$0000325C

l00003108:
	lea	-$06A8(a5),a0
	move.b	(a0,d3),d0
	btst.w	#$0000,d0
	beq	$0000325C

l00003118:
	btst.w	#$0006,d0
	bne	$0000325C

l00003120:
	move.l	$0010(a6),d0
	beq	$00003144

l00003126:
	moveq	#$01,d4
	cmp.l	d0,d4
	beq	$0000314C

l0000312C:
	moveq	#$02,d2
	cmp.l	d0,d2
	beq	$0000317C

l00003132:
	moveq	#$16,d0
	move.l	d0,-$06C4(a5)
	moveq	#-$01,d0
	movem.l	(a7)+,d3-d4/a2
	unlk	a6
	rts
00003142       4E 71                                       Nq            

l00003144:
	move.l	$000C(a6),d4
	bra	$000031A8
0000314A                               4E 71                       Nq    

l0000314C:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l00003154:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$00003154

l00003160:
	lea	-$0668(a5),a0
	move.w	($02,a0,d3*4),-$0038(a6)
	lea	-$0050(a6),a0
	illegal	#$A018
	move.l	$000C(a6),d4
	add.l	-$0022(a6),d4
	bra	$000031A8
0000317A                               4E 71                       Nq    

l0000317C:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l00003184:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$00003184

l00003190:
	lea	-$0668(a5),a0
	move.w	($02,a0,d3*4),-$0038(a6)
	lea	-$0050(a6),a0
	illegal	#$A011
	move.l	$000C(a6),d4
	add.l	-$0034(a6),d4

l000031A8:
	tst.w	d0
	bne	$00003238

l000031AE:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l000031B6:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$000031B6

l000031C2:
	lsl.l	#$02,d3
	lea	-$0668(a5),a2
	adda.l	d3,a2
	move.w	$0002(a2),-$0038(a6)
	move.w	#$0001,-$0024(a6)
	move.l	d4,-$0022(a6)
	lea	-$0050(a6),a0
	illegal	#$A044
	cmpi.w	#$FFD9,d0
	bne	$00003238

l000031E6:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l000031EE:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$000031EE

l000031FA:
	move.w	$0002(a2),-$0038(a6)
	move.l	d4,-$0034(a6)
	lea	-$0050(a6),a0
	illegal	#$A012
	tst.w	d0
	bne	$00003238

l0000320E:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l00003216:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$00003216

l00003222:
	move.w	#$0001,-$0024(a6)
	move.w	$0002(a2),-$0038(a6)
	move.l	d4,-$0022(a6)
	lea	-$0050(a6),a0
	illegal	#$A044

l00003238:
	tst.w	d0
	beq	$00003250

l0000323C:
	move.l	d0,-(a7)
	jsr.l	$00AA(a5)
	addq.w	#$04,a7
	moveq	#-$01,d0
	movem.l	(a7)+,d3-d4/a2
	unlk	a6
	rts
0000324E                                           4E 71               Nq

l00003250:
	move.l	-$0022(a6),d0
	movem.l	(a7)+,d3-d4/a2
	unlk	a6
	rts

l0000325C:
	moveq	#$09,d0
	move.l	d0,-$06C4(a5)
	moveq	#$00,d0
	move.l	d0,-$06C0(a5)
	moveq	#-$01,d0
	movem.l	(a7)+,d3-d4/a2
	unlk	a6
	rts
00003272       00 00                                       ..            

;; fn00003274: 00003274
;;   Called from:
;;     000020AC (in fn00002068)
fn00003274 proc
	link	a6,#$FFB0
	move.l	d3,-(a7)
	move.l	a2,-(a7)
	moveq	#$00,d0
	move.l	$0008(a6),d3
	cmp.l	-$06AC(a5),d3
	bcc	$00003324

l0000328A:
	lea	-$06A8(a5),a2
	adda.l	d3,a2
	btst.l	d0,(a2)
	beq	$00003324

l00003296:
	btst.w	#$0006,(a2)
	bne	$00003300

l0000329C:
	lea	-$0668(a5),a0
	move.l	(a0,d3*4),d1
	moveq	#-$01,d2
	cmp.l	d1,d2
	bne	$000032B4

l000032AA:
	moveq	#$00,d2
	move.l	d2,(a0,d3*4)
	bra	$00003300
000032B2       4E 71                                       Nq            

l000032B4:
	move.w	d1,-$0038(a6)
	moveq	#$00,d2
	move.l	d2,-$003E(a6)
	lea	-$0050(a6),a0
	illegal	#$A001
	tst.w	d0
	beq	$000032DC

l000032C8:
	move.l	d0,-(a7)
	jsr.l	$00AA(a5)
	addq.w	#$04,a7
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	move.l	(a7)+,d3
	unlk	a6
	rts
000032DA                               4E 71                       Nq    

l000032DC:
	moveq	#$00,d0
	lea	-$0050(a6),a0
	moveq	#$04,d1

l000032E4:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$000032E4

l000032F0:
	lea	-$02C0(a5),a0
	move.w	(a0,d3*2),-$003A(a6)
	lea	-$0050(a6),a0
	illegal	#$A013

l00003300:
	clr.b	(a2)
	tst.w	d0
	beq	$00003318

l00003306:
	move.l	d0,-(a7)
	jsr.l	$00AA(a5)
	addq.w	#$04,a7
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	move.l	(a7)+,d3
	unlk	a6
	rts

l00003318:
	moveq	#$00,d0
	movea.l	(a7)+,a2
	move.l	(a7)+,d3
	unlk	a6
	rts
00003322       4E 71                                       Nq            

l00003324:
	moveq	#$09,d0
	move.l	d0,-$06C4(a5)
	moveq	#$00,d0
	move.l	d0,-$06C0(a5)
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	move.l	(a7)+,d3
	unlk	a6
	rts
0000333A                               00 00                       ..    
