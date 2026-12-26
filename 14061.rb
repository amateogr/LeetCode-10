def min_queen_moves(source, target)
  sr, sc = source
  tr, tc = target
  return 0 if sr == tr && sc == tc
  return 1 if sr == tr || sc == tc || (sr - tr).abs == (sc - tc).abs

  2
end