def are_similar(mat, k)
  n = mat[0].length
  shift = k % n
  return true if shift == 0

  mat.all? do |row|
    i = 0
    matched = true
    while i < n
      j = i + shift
      j -= n if j >= n
      if row[i] != row[j]
        matched = false
        break
      end
      i += 1
    end
    matched
  end
end