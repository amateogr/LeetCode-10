def orderly_queue(s, k)
  return s.bytes.sort!.pack('C*') if k > 1

  n = s.bytesize
  i = 0
  j = 1
  l = 0
  while i < n && j < n && l < n
    a = s.getbyte((i + l) % n)
    b = s.getbyte((j + l) % n)
    if a == b
      l += 1
    else
      if a > b
        i += l + 1
      else
        j += l + 1
      end
      j += 1 if i == j
      l = 0
    end
  end
  start = i < j ? i : j
  s.byteslice(start, n - start) << s.byteslice(0, start)
end
