class Solution:
    def minMoves(self, sx: int, sy: int, tx: int, ty: int) -> int:
        if sx == 0 and sy == 0:
            return 0 if tx == 0 and ty == 0 else -1
        moves = 0
        while tx != sx or ty != sy:
            if tx < sx or ty < sy:
                return -1
            if tx == ty:
                if sx == 0:
                    tx = 0
                elif sy == 0:
                    ty = 0
                else:
                    return -1
                moves += 1
                continue
            if tx > ty:
                if tx >= 2 * ty:
                    if tx & 1:
                        return -1
                    tx >>= 1
                else:
                    tx -= ty
            else:
                if ty >= 2 * tx:
                    if ty & 1:
                        return -1
                    ty >>= 1
                else:
                    ty -= tx
            moves += 1
        return moves