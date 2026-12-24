def count_points(points, queries)
  q_len = queries.length
  p_len = points.length
  ans = Array.new(q_len, 0)
  j = 0
  while j < q_len
    q = queries[j]
    qx = q[0]
    qy = q[1]
    r2 = q[2] * q[2]
    cnt = 0
    i = 0
    while i < p_len
      p = points[i]
      dx = p[0] - qx
      dy = p[1] - qy
      cnt += 1 if dx * dx + dy * dy <= r2
      i += 1
    end
    ans[j] = cnt
    j += 1
  end
  ans
end
