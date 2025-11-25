using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ePraksa.Application.Modules.User.Commands.EnableUser
{
    public class EnableUserCommandHandler(IAppDbContext ctx)
    : IRequestHandler<EnableUserCommand>
    {
        public async Task Handle(EnableUserCommand req, CancellationToken ct)
        {
            var user = await ctx.Users.FirstOrDefaultAsync(x => x.Id == req.Id, ct)
                ?? throw new ePraksaNotFoundException("User not found");

            user.IsEnabled = true;

            await ctx.SaveChangesAsync(ct);
        }
    }

}
