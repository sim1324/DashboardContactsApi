CREATE OR REPLACE FUNCTION public.func_get_organization_count()
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN (
        SELECT COUNT(*) FROM public."Contacts" 
        WHERE "IsOrganization"=TRUE
        AND "IsDeleted"=FALSE
        AND "IsArchived"=FALSE
    );
END;
$$;