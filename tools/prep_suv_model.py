# Bronco 2 hàng ghế → xe 7 chỗ: kéo dài khoang giữa ghế trước và băng sau (thêm chỗ cho hàng ghế giữa),
# bỏ mặt kính (đen đặc, chặn tầm nhìn). Chạy lại từ file gốc tải về.
import sys
src, dst = sys.argv[1], sys.argv[2]
ZA, ZB, E = -0.10, -0.35, 0.80   # z > ZA giữ nguyên; z < ZB lùi E; giữa thì kéo giãn tuyến tính

def stretch(z):
    if z >= ZA: return z
    if z <= ZB: return z - E
    t = (ZA - z) / (ZA - ZB)
    return z - E * t

out, mat, dropped = [], None, 0
for line in open(src, encoding='utf-8'):
    if line.startswith('mtllib'): continue
    if line.startswith('usemtl'): mat = line.split()[1]
    if line.startswith('v '):
        x, y, z = map(float, line.split()[1:4])
        line = f'v {x:.6f} {y:.6f} {stretch(z):.6f}\n'
    if line.startswith('f ') and mat == 'Windows':
        dropped += 1
        continue
    out.append(line)
open(dst, 'w', encoding='utf-8').writelines(out)
assert dropped > 0
print('dropped window faces', dropped)
