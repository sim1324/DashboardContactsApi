CREATE OR REPLACE FUNCTION public.func_get_active_user_count()
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN (
        SELECT COUNT(*) FROM public."Contacts" 
        WHERE "IsOrganization"=FALSE
        AND "IsDeleted"=FALSE
        AND "IsArchived"=FALSE
        AND "IsLead"=FALSE
        AND "IsBlocked"=FALSE
        AND "IsSystem"=FALSE
    );
END;
$$;