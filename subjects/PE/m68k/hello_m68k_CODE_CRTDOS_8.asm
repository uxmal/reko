;;; Segment CODE:CRTDOS#8 (00003340)

;; fn00003340: 00003340
;;   Called from:
;;     00002FD8 (in fn00002F50)
;;     000030D2 (in fn0000300C)
;;     0000323E (in fn000030F4)
;;     000032CA (in fn00003274)
;;     00003308 (in fn00003274)
;;     0000340A (in fn00003388)
fn00003340 proc
	link	a6,#$0000
	lea	-$044C(a5),a1
	move.w	$000A(a6),d1
	move.w	d1,d0
	ext.l	d0
	move.l	d0,-$06C0(a5)
	moveq	#$00,d2
	lea	-$0504(a5),a0
	move.l	a0,d0

l0000335C:
	movea.l	d0,a0
	cmp.w	(a0),d1
	beq	$00003374

l00003362:
	addq.l	#$04,d0
	addq.l	#$01,d2
	cmp.l	a1,d0
	bcs	$0000335C

l0000336A:
	moveq	#$16,d0
	move.l	d0,-$06C4(a5)
	unlk	a6
	rts

l00003374:
	lea	-$0502(a5),a0
	moveq	#$00,d0
	move.w	(a0,d2*4),d0
	move.l	d0,-$06C4(a5)
	unlk	a6
	rts
00003386                   00 00                               ..        

;; fn00003388: 00003388
;;   Called from:
;;     000020C4 (in fn00002068)
fn00003388 proc
	link	a6,#$FEB0
	move.l	a2,-(a7)
	movea.l	$0008(a6),a2
	tst.b	(a2)
	beq	$00003420

l00003398:
	movea.l	a2,a0
	lea	$0001(a0),a1

l0000339E:
	tst.b	(a0)+
	bne	$0000339E

l000033A2:
	suba.l	a1,a0
	cmpa.w	#$00FF,a0
	bhi	$00003420

l000033AA:
	lea	-$0100(a6),a0

l000033AE:
	move.b	(a2)+,(a0)+
	bne	$000033AE

l000033B2:
	pea	-$0100(a6)
	jsr.l	$00BA(a5)
	addq.w	#$04,a7
	moveq	#$00,d0
	lea	-$0150(a6),a0
	moveq	#$04,d1

l000033C4:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$000033C4

l000033D0:
	lea	-$0100(a6),a0
	move.l	a0,-$013E(a6)
	lea	-$0150(a6),a0
	illegal	#$A00C
	tst.w	d0
	bne	$00003404

l000033E2:
	moveq	#$00,d0
	lea	-$0150(a6),a0
	moveq	#$04,d1

l000033EA:
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	move.l	d0,(a0)+
	dbra	d1,$000033EA

l000033F6:
	lea	-$0100(a6),a0
	move.l	a0,-$013E(a6)
	lea	-$0150(a6),a0
	illegal	#$A009

l00003404:
	tst.w	d0
	beq	$00003418

l00003408:
	move.l	d0,-(a7)
	jsr.l	fn00003340                                           ; -$00CA(pc)
	addq.w	#$04,a7
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts

l00003418:
	moveq	#$00,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts

l00003420:
	moveq	#$02,d2
	move.l	d2,-$06C4(a5)
	moveq	#-$01,d0
	movea.l	(a7)+,a2
	unlk	a6
	rts
0000342E                                           00 00               ..
