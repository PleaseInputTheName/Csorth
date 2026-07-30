import os
import sys
from pathlib import Path


def count_file(file_path):
    """统计单个文件的行数和字符数，返回 (行数, 字符数)"""
    try:
        with open(file_path, "r", encoding="utf-8") as f:
            content = f.read()
            lines = content.splitlines()
            line_count = len(lines)  # 行数（不包含末尾空行，但包含中间空行）
            char_count = len(content)  # 字符数（包含换行符等所有字符）
            return line_count, char_count
    except Exception as e:
        print(f"读取文件 {file_path} 出错: {e}", file=sys.stderr)
        return 0, 0


def walk_cs_files(root_dir):
    """递归遍历目录，生成所有 .cs 文件的路径"""
    root = Path(root_dir)
    for entry in root.rglob("*.cs"):
        if entry.is_file():
            yield entry


def main():
    # 如果命令行提供了目录参数，则使用它，否则使用当前目录
    if len(sys.argv) > 1:
        root_dir = sys.argv[1]
    else:
        root_dir = "."

    if not os.path.isdir(root_dir):
        print(f"错误：'{root_dir}' 不是一个有效的目录", file=sys.stderr)
        sys.exit(1)

    total_lines = 0
    total_chars = 0
    file_count = 0

    print(f"开始统计目录 '{root_dir}' 下的 .cs 文件...\n")
    print(f"{'文件路径':<60} {'行数':>8} {'字符数':>10}")
    print("-" * 80)

    for cs_file in walk_cs_files(root_dir):
        lines, chars = count_file(cs_file)
        total_lines += lines
        total_chars += chars
        file_count += 1
        # 输出每个文件的统计结果（路径过长时截断显示）
        path_str = str(cs_file)
        if len(path_str) > 58:
            path_str = "..." + path_str[-55:]
        print(f"{path_str:<60} {lines:>8} {chars:>10}")

    print("-" * 80)
    print(f"{'总计':<60} {total_lines:>8} {total_chars:>10}")
    print(f"\n共统计了 {file_count} 个 .cs 文件。")


if __name__ == "__main__":
    main()
