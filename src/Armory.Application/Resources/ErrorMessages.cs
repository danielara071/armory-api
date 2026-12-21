using System.Resources;

namespace Armory.Application.Resources;

public static class ErrorMessages
{
    private static readonly ResourceManager Resources = new(typeof(ErrorMessages));

    public static string NameRequired => Resources.GetString(nameof(NameRequired))!;
    public static string NameTooLong => Resources.GetString(nameof(NameTooLong))!;
    public static string NameAlreadyInUse => Resources.GetString(nameof(NameAlreadyInUse))!;
    public static string DescriptionTooLong => Resources.GetString(nameof(DescriptionTooLong))!;
    public static string ClassHasWeapons => Resources.GetString(nameof(ClassHasWeapons))!;
    public static string RarityNotFound => Resources.GetString(nameof(RarityNotFound))!;
    public static string PriceRequired => Resources.GetString(nameof(PriceRequired))!;
    public static string PriceTooManyDecimals => Resources.GetString(nameof(PriceTooManyDecimals))!;
    public static string PriceOutsideRange => Resources.GetString(nameof(PriceOutsideRange))!;
    public static string ClassesRequired => Resources.GetString(nameof(ClassesRequired))!;
    public static string DuplicateClasses => Resources.GetString(nameof(DuplicateClasses))!;
    public static string ClassesNotFound => Resources.GetString(nameof(ClassesNotFound))!;
    public static string RarityClassLimitSingular => Resources.GetString(nameof(RarityClassLimitSingular))!;
    public static string RarityClassLimitPlural => Resources.GetString(nameof(RarityClassLimitPlural))!;
    public static string WeaponReferenceNotFound => Resources.GetString(nameof(WeaponReferenceNotFound))!;
    public static string InvalidPage => Resources.GetString(nameof(InvalidPage))!;
    public static string InvalidPageSize => Resources.GetString(nameof(InvalidPageSize))!;
    public static string WeaponNotFound => Resources.GetString(nameof(WeaponNotFound))!;
    public static string ClassNotFound => Resources.GetString(nameof(ClassNotFound))!;
    public static string InvalidValue => Resources.GetString(nameof(InvalidValue))!;
    public static string InternalError => Resources.GetString(nameof(InternalError))!;
    public static string RequestFailed => Resources.GetString(nameof(RequestFailed))!;
    public static string MissingDefaultConnection => Resources.GetString(nameof(MissingDefaultConnection))!;
}
