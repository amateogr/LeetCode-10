def result_array(nums, k, queries)
  n = nums.length
  qlen = queries.length
  if k == 1
    res = Array.new(qlen)
    i = 0
    while i < qlen
      res[i] = n - queries[i][2]
      i += 1
    end
    return res
  end

  size = 1
  size <<= 1 while size < n
  tree_len = size << 1
  prod = Array.new(tree_len, 1)
  c0 = Array.new(tree_len, 0)
  c1 = Array.new(tree_len, 0)
  c2 = Array.new(tree_len, 0)
  c3 = Array.new(tree_len, 0)
  c4 = Array.new(tree_len, 0)

  mul = Array.new(25, 0)
  a = 0
  while a < 5
    b = 0
    while b < 5
      mul[a * 5 + b] = (a * b) % k
      b += 1
    end
    a += 1
  end

  i = 0
  while i < n
    node = size + i
    rem = nums[i] % k
    prod[node] = rem
    if rem == 0
      c0[node] = 1
    elsif rem == 1
      c1[node] = 1
    elsif rem == 2
      c2[node] = 1
    elsif rem == 3
      c3[node] = 1
    else
      c4[node] = 1
    end
    i += 1
  end

  node = size - 1
  while node >= 1
    ln = node << 1
    rn = ln + 1
    lp = prod[ln]
    m = lp * 5
    prod[node] = mul[m + prod[rn]]
    v0 = c0[ln]
    v1 = c1[ln]
    v2 = c2[ln]
    v3 = c3[ln]
    v4 = c4[ln]

    r = c0[rn]
    if r > 0
      t = mul[m]
      t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
    end
    r = c1[rn]
    if r > 0
      t = mul[m + 1]
      t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
    end
    r = c2[rn]
    if r > 0
      t = mul[m + 2]
      t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
    end
    r = c3[rn]
    if r > 0
      t = mul[m + 3]
      t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
    end
    r = c4[rn]
    if r > 0
      t = mul[m + 4]
      t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
    end

    c0[node] = v0
    c1[node] = v1
    c2[node] = v2
    c3[node] = v3
    c4[node] = v4
    node -= 1
  end

  lnodes = Array.new(25)
  rnodes = Array.new(25)
  res = Array.new(qlen)
  qi = 0

  while qi < qlen
    q = queries[qi]
    node = size + q[0]
    rem = q[1] % k
    prod[node] = rem
    c0[node] = 0
    c1[node] = 0
    c2[node] = 0
    c3[node] = 0
    c4[node] = 0
    if rem == 0
      c0[node] = 1
    elsif rem == 1
      c1[node] = 1
    elsif rem == 2
      c2[node] = 1
    elsif rem == 3
      c3[node] = 1
    else
      c4[node] = 1
    end

    node >>= 1
    while node >= 1
      ln = node << 1
      rn = ln + 1
      lp = prod[ln]
      m = lp * 5
      prod[node] = mul[m + prod[rn]]
      v0 = c0[ln]
      v1 = c1[ln]
      v2 = c2[ln]
      v3 = c3[ln]
      v4 = c4[ln]

      r = c0[rn]
      if r > 0
        t = mul[m]
        t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
      end
      r = c1[rn]
      if r > 0
        t = mul[m + 1]
        t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
      end
      r = c2[rn]
      if r > 0
        t = mul[m + 2]
        t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
      end
      r = c3[rn]
      if r > 0
        t = mul[m + 3]
        t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
      end
      r = c4[rn]
      if r > 0
        t = mul[m + 4]
        t == 0 ? v0 += r : (t == 1 ? v1 += r : (t == 2 ? v2 += r : (t == 3 ? v3 += r : v4 += r)))
      end

      c0[node] = v0
      c1[node] = v1
      c2[node] = v2
      c3[node] = v3
      c4[node] = v4
      node >>= 1
    end

    l = q[2] + size
    r = n - 1 + size
    tx = q[3]
    lcnt = 0
    rcnt = 0
    while l <= r
      if (l & 1) == 1
        lnodes[lcnt] = l
        lcnt += 1
        l += 1
      end
      if (r & 1) == 0
        rnodes[rcnt] = r
        rcnt += 1
        r -= 1
      end
      l >>= 1
      r >>= 1
    end

    cp = 1
    ans = 0
    li = 0
    while li < lcnt
      nd = lnodes[li]
      m = cp * 5
      ans += c0[nd] if mul[m] == tx
      ans += c1[nd] if mul[m + 1] == tx
      ans += c2[nd] if mul[m + 2] == tx
      ans += c3[nd] if mul[m + 3] == tx
      ans += c4[nd] if mul[m + 4] == tx
      cp = mul[m + prod[nd]]
      li += 1
    end

    ri = rcnt - 1
    while ri >= 0
      nd = rnodes[ri]
      m = cp * 5
      ans += c0[nd] if mul[m] == tx
      ans += c1[nd] if mul[m + 1] == tx
      ans += c2[nd] if mul[m + 2] == tx
      ans += c3[nd] if mul[m + 3] == tx
      ans += c4[nd] if mul[m + 4] == tx
      cp = mul[m + prod[nd]]
      ri -= 1
    end

    res[qi] = ans
    qi += 1
  end

  res
end