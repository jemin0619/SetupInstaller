using Microsoft.EntityFrameworkCore;
using SetupInstaller.Domain.Entities;
using SetupInstaller.Domain.Ports;
using SetupInstaller.Infrastructure.Persistence.Entities;

namespace SetupInstaller.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core + SQLite 기반의 SpecData 레포지토리.
/// SpecItem은 자기 참조 트리 구조이며, DB에서 전체를 로드한 뒤 메모리에서 트리를 재구성합니다.
/// </summary>
public class EfSpecRepository : ISpecRepository
{
    private readonly AppDbContext _context;

    public EfSpecRepository(AppDbContext context)
    {
        _context = context;
    }

    public SpecData Load()
    {
        // 모든 노드를 한 번에 로드 (무제한 깊이 대응)
        var all = _context.SpecItems
            .OrderBy(i => i.SortOrder)
            .ToList();

        var roots = BuildTree(all, parentId: null);

        return new SpecData
        {
            Items = roots.Select(ToDomain).ToList()
        };
    }

    public void Save(SpecData data)
    {
        // 기존 전체 삭제 (루트 삭제 시 Cascade로 자식까지 삭제)
        var existing = _context.SpecItems.Where(i => i.ParentId == null).ToList();
        _context.SpecItems.RemoveRange(existing);
        _context.SaveChanges();

        // 새 트리 저장
        int sortOrder = 0;
        foreach (var item in data.Items)
            _context.SpecItems.Add(ToRecord(item, ref sortOrder));

        _context.SaveChanges();
    }

    // ── DB 레코드 → 메모리 트리 재구성 ──────────────────────────────────────

    private static List<SpecItemRecord> BuildTree(List<SpecItemRecord> all, int? parentId)
    {
        return all
            .Where(i => i.ParentId == parentId)
            .OrderBy(i => i.SortOrder)
            .Select(i =>
            {
                i.Children = BuildTree(all, i.Id);
                return i;
            })
            .ToList();
    }

    // ── Record → Domain ───────────────────────────────────────────────────

    private static SpecItem ToDomain(SpecItemRecord r) => new()
    {
        Name      = r.Name,
        Value     = r.RawValue,
        ValueKind = (SpecValueKind)r.ValueKind,
        Children  = r.Children.Select(ToDomain).ToList(),
    };

    // ── Domain → Record ───────────────────────────────────────────────────

    private static SpecItemRecord ToRecord(SpecItem item, ref int sortOrder)
    {
        var record = new SpecItemRecord
        {
            Name      = item.Name,
            RawValue  = item.Value,
            ValueKind = (int)item.ValueKind,
            SortOrder = sortOrder++,
        };

        // EF Core가 Children 탐색 프로퍼티를 통해 ParentId FK를 자동으로 해결
        foreach (var child in item.Children)
            record.Children.Add(ToRecord(child, ref sortOrder));

        return record;
    }
}
