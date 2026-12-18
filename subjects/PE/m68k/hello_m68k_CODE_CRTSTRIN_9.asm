;;; Segment CODE:CRTSTRIN#9 (00003434)

;; fn00003434: 00003434
;;   Called from:
;;     000033B6 (in fn00003388)
fn00003434 proc
	link	a6,#$0000
	movea.l	$0008(a6),a0
	move.l	a0,d0
	beq	$00003464

l00003440:
	tst.b	(a0)
	beq	$00003464

l00003444:
	movea.l	d0,a1
	move.b	(a0),d0

l00003448:
	addq.w	#$01,a1
	move.b	(a1),d1
	move.b	d0,(a1)
	move.b	d1,d0
	bne	$00003448

l00003452:
	suba.l	a0,a1
	move.l	#$000000FF,d0
	cmpa.l	d0,a1
	blt	$00003460

l0000345E:
	movea.l	d0,a1

l00003460:
	move.l	a1,d0
	move.b	d0,(a0)

l00003464:
	move.l	a0,d0
	unlk	a6
	rts
0000346A                               00 00                       ..    
