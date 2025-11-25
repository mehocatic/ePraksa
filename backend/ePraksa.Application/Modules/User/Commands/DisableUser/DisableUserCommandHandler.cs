using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.User.Commands.DisableUser
{
    public class DisableUserCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DisableUserCommand>
    {
        public async Task Handle(DisableUserCommand req, CancellationToken ct)
        {
            var user = await ctx.Users.FirstOrDefaultAsync(x => x.Id == req.Id, ct)
                ?? throw new ePraksaNotFoundException("User not found");

            user.IsEnabled = false;

            await ctx.SaveChangesAsync(ct);
        }
    }

}
