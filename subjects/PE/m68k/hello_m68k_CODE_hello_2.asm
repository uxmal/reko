;;; Segment CODE:hello#2 (0000144C)

;; fn0000144C: 0000144C
;;   Called from:
;;     000021DC (in fn00002134)
fn0000144C proc
	link	a6,#$0000
	pea	-$0A98(a5)
	jsr.l	$0032(a5)
	addq.w	#$04,a7
	moveq	#$00,d0
	bra	$00001460

l00001460:
	unlk	a6
	rts
