def check_two_chessboards(coordinate1, coordinate2)
  (coordinate1.getbyte(0) ^ coordinate1.getbyte(1) ^ coordinate2.getbyte(0) ^ coordinate2.getbyte(1)).even?
end