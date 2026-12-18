;;; Segment CODE:Main#10 (00003470)

;; fn00003470: 00003470
;;   Called from:
;;     000022EE (in fn000022C4)
;;     000022FC (in fn000022C4)
fn00003470 proc
	movea.l	(a7)+,a1
	move.b	(a7)+,d1
	move.w	(a7)+,d0
	tst.b	d1
	beq	$0000347E

l0000347A:
	illegal	#$A746
	bra	$00003480

l0000347E:
	illegal	#$A346

l00003480:
	move.l	a0,(a7)
	jmp.l	(a1)
