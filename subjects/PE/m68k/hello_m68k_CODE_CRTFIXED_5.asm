;;; Segment CODE:CRTFIXED#5 (00002498)

;; fn00002498: 00002498
;;   Called from:
;;     000023AA (in fn00002354)
fn00002498 proc
	tst.l	-$055C(a5)
	bne	$000024A2

l000024A0:
	illegal	#$A9F4

l000024A2:
	movea.l	-$055C(a5),a7
	rts

;; fn000024A8: 000024A8
;;   Called from:
;;     000021AC (in fn00002134)
fn000024A8 proc
	move.l	a6,d0
	rts
