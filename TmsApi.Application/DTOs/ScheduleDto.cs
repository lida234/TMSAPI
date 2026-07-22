namespace TmsApi.Application.Dtos;

public record ScheduleDto(
    int StudentId,
    IReadOnlyList<ScheduleItemDto> Items
);